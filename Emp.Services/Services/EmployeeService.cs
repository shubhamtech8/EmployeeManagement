using AutoMapper;
using Azure;
using Emp.Common.HashPassword;
using Emp.Common.TokenCreation;
using Emp.Module.DataModel;
using Emp.Module.ViewModel;
using Emp.Repository.IRepository;
using Emp.Services.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using OfficeOpenXml;
using System.ComponentModel;
using System.Security.Claims;
using System.Text;
using static Emp.Module.Enum.StatusEnum;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Emp.Services.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly AutoMapper.IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtService _jwtService;
        public readonly IDistributedCache _distributedCache;

        public EmployeeService(IEmployeeRepository repository, AutoMapper.IMapper mapper, IPasswordHasher passwordHasher ,IJwtService jwtService, IDistributedCache distributedCache )
        {
            _repository = repository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _jwtService = jwtService;
            _distributedCache = distributedCache;
        }
             
        private string KeyName = "Master";
        public async Task<ApiResponse> GetEmployees()
        {
            string SerializeList = string.Empty;
            var response = new ApiResponse();
          
            var EncodedList = await _distributedCache.GetAsync(KeyName);
            if (EncodedList != null) 
            {
                
                response.StatusCode = 200;
                response.Message = StatusCode.Success.ToString();
                response.Data = new List<GetEmployeeDto>();
                SerializeList = Encoding.UTF8.GetString(EncodedList);
                response.Data = JsonConvert.DeserializeObject<List<GetEmployeeDto>>(SerializeList);
                return response;
            }
            else
            {
                try
                {
                    List<TblEmployee> data = await _repository.GetEmploy();
                    if (data == null)
                    {
                        response.StatusCode = 404;
                        response.Message = StatusCode.NotFound.ToString();
                        response.Data = null;
                        return response;
                    }

                    var employees = data
                     .Where(e => e.isDeleted == 0)
                     .ToList();

                    response.StatusCode = 200;
                    response.Message = StatusCode.Success.ToString();

                    response.Data = _mapper.Map<List<GetEmployeeDto>>(employees);

                    //response.Data = data.Select(e => new GetEmployeeDto
                    //{
                    //    EmployeeID = e.EmployeeID,
                    //    FirstName = e.FirstName,
                    //    LastName = e.LastName,
                    //    GenderID = e.GenderID,
                    //    DateOfBirth = e.DateOfBirth,
                    //    HireDate = e.HireDate,
                    //    DepartmentID = e.DepartmentID,
                    //    CreatedBy = e.CreatedBy,
                    //    CreatedDate = e.CreatedDate,

                    //}).ToList();

                    if(response.Data != null)
                    {
                        SerializeList = JsonConvert.SerializeObject(response.Data);
                        EncodedList = Encoding.UTF8.GetBytes(SerializeList);
                        var options = new DistributedCacheEntryOptions()
                            .SetSlidingExpiration(TimeSpan.FromMinutes(20))
                            .SetAbsoluteExpiration(TimeSpan.FromHours(6));
                        await _distributedCache.SetAsync(KeyName, EncodedList,options);
                    }
                    return response;
                }

                catch (Exception ex)
                {
                    response.StatusCode = 500;
                    response.Message = "An error occurred: " + ex.Message;
                    response.Data = null;
                    return response;
                }
            }
                
        }

        public async Task<ApiResponse> AddEmployee(UpdateDto getEmployeeDto, GetEmployeeDto employee)
        {
            var response = new ApiResponse();
            try
            {
                var EmployeeEntity = _mapper.Map<TblEmployee>(getEmployeeDto);

                EmployeeEntity.CreatedBy = employee.EmployeeId.ToString();
                EmployeeEntity.CreatedDate = DateTime.UtcNow;
                EmployeeEntity.Password = _passwordHasher.EncryptPassword(EmployeeEntity.Password);
                EmployeeEntity.Lastlogin = DateTime.UtcNow;

                var data = await _repository.AddEmployee(EmployeeEntity);

                if (data.EmployeeID != 0)
                {
                    response.StatusCode = 200;
                    response.Data = data;
                    response.Message = StatusCode.Success.ToString();
                }

                return response;
            }

            catch (DbUpdateException ex)
            {
                response.StatusCode = 500;
                response.Message = "Database update failed: " + ex.Message;
                response.Data = null;
                return response;
            }

            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Data = null;
                response.Message = "An error occured" + ex.Message;
                return response;
            }
        }

        public async Task<ApiResponse> LoginUser(LoginDto loginDto)
        {
            var response = new ApiResponse();
            try
            {
                var Employee = await _repository.GetEmail(loginDto.Email);

                if (Employee == null || !_passwordHasher.VerifyPassword(Employee.Password, loginDto.Password))
                {
                    response.StatusCode = 404;
                    response.Message = "Invalid credentials";
                    response.Data = null;
                    return response;
                }

                // Generate JWT
                var token = _jwtService.GenerateJWTToken(Employee);

                // Generate Refresh Token
                var refreshToken = RefreshTokenGenerator.GenerateRefreshToken();
                Employee.RefreshToken = refreshToken;
                Employee.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); // e.g., 7 days validity

                await _repository.UpdateEmployee(Employee); // Save refresh token to DB

                var EmployeeEntity = _mapper.Map<LoginEmployeeDto>(Employee);

                response.StatusCode = 200;
                response.Message = StatusCode.Success.ToString();
                response.Data = new
                {
                    AccessToken = token,
                    RefreshToken = refreshToken,
                    Employee = EmployeeEntity
                };

                return response;

            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Data = null;
                response.Message = "An error occurred: " + ex.Message;
                return response;
            }
        }

        public async Task<ApiResponse> GetEmployeeByIDAsync(int id)
        {

            var response = new ApiResponse();
            try
            {
                var Employee = await _repository.GetEmployeeByIDAsync(id);
                var EmployeeEntity = _mapper.Map<LoginEmployeeDto>(Employee);


                if (Employee == null)
                {
                    response.StatusCode = 404;
                    response.Message = "Not able to found";
                    response.Data = null;
                    return response;
                }
                else
                {
                    response.StatusCode = 200;
                    response.Message = "Success";
                    response.Data = EmployeeEntity;
                    return response;
                }
            }

            catch(Exception ex)
            {
                response.StatusCode = 500;
                response.Data = null;
                response.Message = "An error occured" + ex.Message;
                return response;
            }
        }
        public async Task<ApiResponse> UpdateEmployee(int id, LoginEmployeeDto updateDto, GetEmployeeDto employee)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var emp = await _repository.GetEmployeeByIDAsync(id);
                if (emp is null)
                {
                    response.StatusCode = 404;
                    response.Data = null;
                    response.Message = "NotFound";
                    return response;
                }

                var EmployeeEntity = _mapper.Map(updateDto,emp);

                EmployeeEntity.UpdatedBy = employee.EmployeeId.ToString();
                EmployeeEntity.UpdatedDate = Convert.ToString(DateTime.UtcNow);
                EmployeeEntity.Password = _passwordHasher.EncryptPassword(EmployeeEntity.Password);

                var data = await _repository.UpdateEmployee(EmployeeEntity);

                if (data is true)
                {
                    response.StatusCode = 200;
                    response.Data = EmployeeEntity;
                    response.Message = "Success";
                    return response;
                }
                else
                {
                    response.StatusCode = 404;
                    response.Data = null;
                    response.Message = "Failure";
                    return response;
                }
                
            }
            catch (Exception ex) {
                response.StatusCode = 500;
                response.Data = null;
                response.Message = ex.Message;
                return response;
            }
        }
        public async Task<ApiResponse> DeleteEmployee(int id, GetEmployeeDto updateemployee)
        {
            ApiResponse response = new ApiResponse();
            try
            {
                var emp = await _repository.GetEmployeeByIDAsync(id);

                if (emp == null)
                {
                    response.StatusCode = 404;
                    response.Data = null;
                    response.Message = "Not Found";
                    return response;
                }
                emp.isDeleted = 1;
                emp.DeletedBy = Convert.ToString(updateemployee.EmployeeId);
                emp.DeletedDate = Convert.ToString(DateTime.UtcNow);

                var data = await _repository.UpdateEmployee(emp);

                response.StatusCode = 200;
                response.Data = data;
                response.Message = "Deleted";
                return response;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Data = null;
                response.Message = ex.Message;
                return response;
            }
        }
        public async Task<ApiResponse> RefreshAccessToken(string refreshToken)
        {
            var response = new ApiResponse();
            try
            {
                var employee = await _repository.GetEmployeeByRefreshToken(refreshToken);

                if (employee == null || employee.RefreshTokenExpiryTime <= DateTime.UtcNow)
                {
                    response.StatusCode = 401;
                    response.Message = "Invalid or expired refresh token";
                    response.Data = null;
                    return response;
                }

                var newJwtToken = _jwtService.GenerateJWTToken(employee);


                response.StatusCode = 200;
                response.Message = StatusCode.Success.ToString();
                response.Data = new
                {
                    AccessToken = newJwtToken
                };

                return response;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Data = null;
                response.Message = "An error occurred: " + ex.Message;
                return response;
            }
        }
        public async Task<ApiResponse> AddEmployeeExcel(IFormFile file, GetEmployeeDto employee)
        {
            ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization");

            var response = new ApiResponse();

            if (file == null || file.Length == 0)
                return new ApiResponse
                {
                    StatusCode = 400,
                    Data = null,
                    Message = "No file uploaded"
                };

            try
            {
                var employees = new List<TblEmployee>();

                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);

                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        int rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var emp = new TblEmployee
                            {
                                FirstName = worksheet.Cells[row, 1].Text,
                                LastName = worksheet.Cells[row, 2].Text,
                                GenderID = Convert.ToInt32(worksheet.Cells[row, 3].Text),
                                DepartmentID = Convert.ToInt32(worksheet.Cells[row, 4].Text),
                                Email = worksheet.Cells[row, 5].Text,
                                Password = _passwordHasher.EncryptPassword(worksheet.Cells[row, 6].Text),
                                CreatedBy = employee.EmployeeId.ToString(),
                                CreatedDate = DateTime.UtcNow,
                                Lastlogin = DateTime.UtcNow
                            };

                            employees.Add(emp);
                        }
                    }
                }

                // Save all employees to DB
                 foreach (var emp in employees)
                    await _repository.AddEmployee(emp);

                response.StatusCode = 200;
                response.Data = "Success";
                response.Message = StatusCode.Success.ToString();
                return response;
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Data = null;
                response.Message = "Error: " + ex.Message;
                return response;
            }
        }
        public async Task<ApiResponse> DownloadExcel(GetEmployeeDto employee)
        {

            var response = new ApiResponse();
            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization");

                // Get employee data
                List<TblEmployee> employees = await _repository.GetEmploy();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Employees");

                    // Header row
                    worksheet.Cells[1, 1].Value = "First Name";
                    worksheet.Cells[1, 2].Value = "Last Name";
                    worksheet.Cells[1, 3].Value = "Email";

                    // Data rows
                    int row = 2;
                    foreach (var emp in employees)
                    {
                        worksheet.Cells[row, 1].Value = emp.FirstName;
                        worksheet.Cells[row, 2].Value = emp.LastName;
                        worksheet.Cells[row, 3].Value = emp.Email;
                        row++;
                    }

                    worksheet.Cells.AutoFitColumns();

                    // Convert Excel to Base64
                    using (var stream = new MemoryStream())
                    {
                        package.SaveAs(stream);
                        var fileBytes = stream.ToArray();
                        var base64File = Convert.ToBase64String(fileBytes);

                        response.StatusCode = 200;
                        response.Message = "Excel file generated successfully.";
                        response.Data = new
                        {
                            FileName = "Employees.xlsx",
                            FileContent = base64File
                        };

                        return response;
                    }
                }
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Message = "Error: " + ex.Message;
                response.Data = null;
                return response;
            }
        }

    }
}

    



