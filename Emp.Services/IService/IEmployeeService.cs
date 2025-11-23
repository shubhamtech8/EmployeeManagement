using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Emp.Module.DataModel;
using Emp.Module.ViewModel;
using Microsoft.AspNetCore.Http;

namespace Emp.Services.IService
{
    public interface IEmployeeService
    {
        Task<ApiResponse> GetEmployees();
        Task<ApiResponse> AddEmployee(UpdateDto getEmployeeDto, GetEmployeeDto employee);
        Task<ApiResponse> LoginUser(LoginDto loginDto);
        Task<ApiResponse> GetEmployeeByIDAsync(int Id);
        Task<ApiResponse> UpdateEmployee(int id, LoginEmployeeDto updateDto, GetEmployeeDto employee);
        Task<ApiResponse> DeleteEmployee(int id,GetEmployeeDto updateEmployee);
        Task<ApiResponse> RefreshAccessToken(string refreshToken);
        Task<ApiResponse> AddEmployeeExcel(IFormFile file, GetEmployeeDto employee);
        Task<ApiResponse> DownloadExcel(GetEmployeeDto employee);
    }
}
