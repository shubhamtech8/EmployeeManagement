using AutoMapper;
using Azure;
using Emp.Common.HashPassword;
using Emp.Module.DataModel;
using Emp.Module.ViewModel;
using Emp.Repository.IRepository;
using Emp.Services.IService;
using Microsoft.EntityFrameworkCore;
using static Emp.Module.Enum.StatusEnum;

namespace Emp.Services.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly AutoMapper.IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        public EmployeeService(IEmployeeRepository repository, AutoMapper.IMapper mapper, IPasswordHasher passwordHasher)
        {
            _repository = repository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }
        public async Task<ApiResponse> GetEmployees()
        {
            var response = new ApiResponse();
            List<TblEmployee> data = await _repository.GetEmploy();
            try
            {
                if (data == null)
                {
                    response.StatusCode = 404;
                    response.Message = StatusCode.NotFound.ToString();
                    response.Data = null;
                    return response;
                }

                response.StatusCode = 200;
                response.Message = StatusCode.Success.ToString();

                response.Data = _mapper.Map<List<GetEmployeeDto>>(data);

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

        public async Task<ApiResponse> AddEmployee(GetEmployeeDto getEmployeeDto)
        {
            var response = new ApiResponse();
            try
            {
         

                var EmployeeEntity = _mapper.Map<TblEmployee>(getEmployeeDto);

                EmployeeEntity.Password = _passwordHasher.EncryptPassword(EmployeeEntity.Password);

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

                if (Employee == null)
                {
                    response.StatusCode = 404;
                    response.Message = "invalid credentials";
                    response.Data = null;
                    return response;
                }
                var EmployeeEntity = _mapper.Map<LoginEmployeeDto>(Employee);

                bool isVerified = _passwordHasher.VerifyPassword(Employee.Password, loginDto.Password);

                if (isVerified)
                {
                    response.StatusCode = 200;
                    response.Message = StatusCode.Success.ToString();
                    response.Data = EmployeeEntity;
                    return response;
                }
                else
                {
                    response.StatusCode = 404;
                    response.Message = "invalid credentials";
                    response.Data = null;
                    return response;
                }

            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Data = null;
                response.Message = "An error occured" + ex.Message;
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
    }
}
