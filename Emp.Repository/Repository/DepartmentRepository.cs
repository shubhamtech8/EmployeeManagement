using Emp.Module.DataModel;
using Emp.Repository.Context;
using Emp.Repository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Repository.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly EmployeeDbContext _context;
        public DepartmentRepository(EmployeeDbContext context) 
        {
            _context = context;
        }

        public async Task<List<TblDepartment>> GetDepartments()
        {
            return await _context.TblDepartment.ToListAsync();           
        }
     }
}
