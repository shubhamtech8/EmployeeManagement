using Emp.Module.ViewModel;
using Emp.Services.IService;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Emp.API.Controllers
{
    [ApiController]
    [Route("api/login")]
    public class LoginController : ControllerBase
    {
        private readonly IEmployeeService _employeeService = null!;

        public LoginController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> loginUser([FromBody] LoginDto loginDto)
        {
            return Ok(await _employeeService.LoginUser(loginDto));
        }
    }
}
