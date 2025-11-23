using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Module.ViewModel
{
    public class GetEmployeeDto
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public int GenderID { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public DateOnly HireDate { get; set; }

        public int DepartmentID { get; set; }
      
        public string? Email { get; set; }   

        public string? Password { get; set; }
        public int EmployeeId { get; set; }

        }
}
