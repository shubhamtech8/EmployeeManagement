using Emp.Module.BaseModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Module.DataModel
{
    public class TblEmployee : CommonEntity
    {
        [Key]
        public int EmployeeID { get; set; }

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public int GenderID { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public DateOnly HireDate { get; set; }

        public int DepartmentID { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Email { get; set; }
        
        public string? Password { get; set; }

        public DateTime Lastlogin { get; set; } 
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime{get;set;}

        public virtual TblDepartment Department { get; set; } = null!;

        public virtual TblGender Gender { get; set; } = null!;
        
    }
}
