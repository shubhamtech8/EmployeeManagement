using Emp.Module.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Emp.API.Controllers
{
    [Authorize]
    public abstract class BaseController : ControllerBase
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public BaseController(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;

        }

        internal GetEmployeeDto getUser()
        {

            GetEmployeeDto employee = new GetEmployeeDto();
            employee.EmployeeId = 1;
            //employee.FirstName = _contextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;
            //employee.LastName = _contextAccessor.HttpContext?.User?.FindFirst("LastName")?.Value;
            //employee.DateOfBirth = DateOnly.Parse(_contextAccessor.HttpContext?.User?.FindFirst("DateOfBirth")?.Value);
            //employee.HireDate = DateOnly.Parse(_contextAccessor.HttpContext?.User?.FindFirst("HireDate")?.Value);
            //employee.DepartmentID = Convert.ToInt32(_contextAccessor.HttpContext?.User?.FindFirst("Department")?.Value);
            //employee.GenderID = Convert.ToInt32(_contextAccessor.HttpContext?.User?.FindFirst("GenderId")?.Value);

            return employee;
        }
    }
}
