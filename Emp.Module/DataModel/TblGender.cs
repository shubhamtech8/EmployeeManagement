using Emp.Module.BaseModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Module.DataModel
{
    public class TblGender : CommonEntity
    {
        [Key]
        public int GenderID { get; set; }

        public string GenderName { get; set; } = null!;

        public virtual ICollection<TblEmployee> TblEmployees { get; set; } = new List<TblEmployee>();
    }
}
