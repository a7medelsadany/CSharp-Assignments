    using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.models
{
    public class Student
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string? Address { get; set; }
        
        [Range(18,60)]
        public int Age { get; set; }
        [ForeignKey(nameof(StudentDepartment))]
        public int Dep_Id { get; set; }
        public virtual Department StudentDepartment { get; set; } = null!;

    }
}
