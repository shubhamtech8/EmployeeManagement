using Emp.Module.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Services.IService
{
    public interface IDepartmentService
    {
        Task<ApiResponse> GetDepartments();
    }
}
