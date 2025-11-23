using Emp.Module.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Repository.IRepository
{
    public interface IDepartmentRepository
    {
        Task<List<TblDepartment>> GetDepartments();
    }
}
