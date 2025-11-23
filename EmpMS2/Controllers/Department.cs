
using Emp.Services.IService;
using Microsoft.AspNetCore.Mvc;

namespace Emp.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Department : BaseController
    {
        private readonly IDepartmentService _departmentService;

        public Department(IHttpContextAccessor contextAccessor, IDepartmentService departmentService) : base(contextAccessor)
        {
            _departmentService = departmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDepartments()
        {
            return Ok(await _departmentService.GetDepartments());
        }
    }
}
