using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        public int Age { get; set; }
        [EmailAddress]
        [DataType(DataType.EmailAddress)]
        public string EmailAddress { get; set; }
        public decimal Salary { get; set; }
        [Phone]
        [DataType(DataType.PhoneNumber)]
        public int phoneNumber { get; set; }

        [ForeignKey(nameof(EmployeeDepartment))]
        public int? FKDepartmentDeptId { get; set; }
        public virtual Department EmployeeDepartment { get; set; } = null!;
    }
}
