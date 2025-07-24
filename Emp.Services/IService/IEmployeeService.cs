using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Emp.Module.DataModel;
using Emp.Module.ViewModel;

namespace Emp.Services.IService
{
    public interface IEmployeeService
    {
        Task<ApiResponse> GetEmployees();
        Task<ApiResponse> AddEmployee(GetEmployeeDto getEmployeeDto);
        Task<ApiResponse> LoginUser(LoginDto loginDto);

        Task<ApiResponse> GetEmployeeByIDAsync(int Id);
    }
}
