using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string? Address { get; set; }
        public decimal HourRateBouns { get; set; }

        [ForeignKey(nameof(DepartmentInstructor))]
        public int Dept_Id { get; set; }
        public virtual Department DepartmentInstructor { get; set; } = null!;

    }
}
