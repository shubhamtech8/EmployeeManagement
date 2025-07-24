using Emp.Module.BaseModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Module.DataModel
{
    public class TblDepartment : CommonEntity
    {
        [Key]
        public int DepartmentID { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public virtual ICollection<TblEmployee> TblDesignations { get; set; } = new List<TblEmployee>();
    }
}
