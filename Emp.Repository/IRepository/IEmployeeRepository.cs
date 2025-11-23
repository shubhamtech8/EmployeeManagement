using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Emp.Module.DataModel;
using Emp.Module.ViewModel;

namespace Emp.Repository.IRepository
{
    public interface IEmployeeRepository
    {
        Task<List<TblEmployee>> GetEmploy();
        Task<TblEmployee> AddEmployee(TblEmployee tblEmployee);

        Task<TblEmployee> GetEmail(string email);
        Task<TblEmployee> GetEmployeeByIDAsync(int Id);
        Task<bool> UpdateEmployee( TblEmployee tblEmployee);
        Task<TblEmployee> GetEmployeeByRefreshToken(string refreshToken);

    }
}
