using Microsoft.AspNetCore.Mvc;
using Emp.Services.IService;
using Emp.Module.ViewModel;

namespace Emp.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            return Ok(await _employeeService.GetEmployees());
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(GetEmployeeDto getEmployeeDto)
        {
            return Ok( await  _employeeService.AddEmployee(getEmployeeDto));
        }

        [HttpGet]
        [Route("{Id:int}")]
        public async Task<IActionResult> GetEmployeeByID(int Id)
        {
            return Ok(await _employeeService.GetEmployeeByIDAsync(Id));
        }
    }
}
