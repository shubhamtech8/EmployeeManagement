using Microsoft.AspNetCore.Mvc;
using Emp.Services.IService;
using Emp.Module.ViewModel;
using Microsoft.AspNetCore.Authorization;

namespace Emp.API.Controllers
{
 
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : BaseController
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService, IHttpContextAccessor httpContextAccessor) : base( httpContextAccessor)
        {
            _employeeService = employeeService; 
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            return Ok(await _employeeService.GetEmployees());
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee(UpdateDto getEmployeeDto)
        {
            GetEmployeeDto employee = getUser();
            return Ok( await _employeeService.AddEmployee(getEmployeeDto,employee));
        }

        [HttpGet]
        [Route("{Id:int}")] 
        public async Task<IActionResult> GetEmployeeByID(int Id)
        {
            return Ok(await _employeeService.GetEmployeeByIDAsync(Id));
        }

        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, LoginEmployeeDto updateDto)
        {
            GetEmployeeDto employee = getUser();
            return Ok(await _employeeService.UpdateEmployee(id, updateDto, employee));
        }

        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            GetEmployeeDto employee = getUser();
            return Ok(await _employeeService.DeleteEmployee(id, employee));
        }
        [HttpPost("EmployeeExcel")]
        public async Task<IActionResult> AddEmployeeExcel(IFormFile file) 
        {
            if(file == null || file.Length == 0)
            {
                return BadRequest("No File Uploaded");
            }
            GetEmployeeDto employee = getUser();
            return Ok(await _employeeService.AddEmployeeExcel(file,employee));
        }
        [HttpPost("DownloadExcel")]
        public async Task<IActionResult> DownloadExcel()
        {
            GetEmployeeDto employee = getUser();
            return Ok(await _employeeService.DownloadExcel(employee));
        }

    }
}
