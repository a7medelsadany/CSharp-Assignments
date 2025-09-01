using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.models
{
    public class Department
    {
        public int Id { get; set; }
        public string DeptName  { get; set; }
        public DateOnly HiringDate { get; set; }

        [ForeignKey(nameof(instructorDepartment))]
        public int? Ins_Id { get; set; }
        public virtual Instructor instructorDepartment { get; set; } = null!;

        public virtual Employee Employees { get; set; }
        public virtual ICollection<Student> Students { get; set; } = new HashSet<Student>();
    }
}
