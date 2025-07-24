using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Emp.Module.BaseModel
{
    public class CommonEntity
    {
        [Required]
        [MaxLength(100)]
        public string? CreatedBy { get; set; } = "abc";
        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string? UpdatedBy { get; set; }
        public string? UpdatedDate { get; set; }
        public string? DeletedBy { get; set; }
        public string? DeletedDate { get; set; }
        [Required]
        public byte isDeleted { get; set; } = 0;
    }
}
