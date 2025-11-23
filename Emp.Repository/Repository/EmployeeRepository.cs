using Emp.Module.DataModel;
using Emp.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Emp.Repository.Context;
using Microsoft.EntityFrameworkCore;
using Emp.Module.ViewModel;
using Microsoft.AspNetCore.Http.HttpResults;
namespace Emp.Repository.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeDbContext _context;
        public EmployeeRepository(EmployeeDbContext context)
        {
            _context = context; 
        }
        public async Task<List<TblEmployee>> GetEmploy()
        {
            var employee = await _context.TblEmployee.ToListAsync();
            return employee;
        }

        public async Task<TblEmployee> AddEmployee(TblEmployee tblEmployee)
        {
             _context.TblEmployee.Add(tblEmployee);
             _context.SaveChanges();
             return tblEmployee;
        }

        public async Task<TblEmployee> GetEmail(string email)
        {
            return  await _context.TblEmployee.FirstOrDefaultAsync(e => e.Email == email);
        }
        public async Task<TblEmployee> GetEmployeeByIDAsync(int id)
        {
            return await _context.TblEmployee.FindAsync(id);
        }
        public async Task<bool> UpdateEmployee( TblEmployee tblEmployee)
        {
            return _context.SaveChanges() > 0;
        }
        public async Task<TblEmployee> GetEmployeeByRefreshToken(string refreshToken)
        {
            return await _context.TblEmployee
                .FirstOrDefaultAsync(e => e.RefreshToken == refreshToken);
        }

    }
}
