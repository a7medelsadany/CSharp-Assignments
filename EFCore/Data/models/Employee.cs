using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFFCore.Data.models
{
    //By Conversion
    internal class Employee
    {
        public int Id { get; set; }//to create primary key=>must public property and int and must "Id"
        public string? EmployeeName { get; set; }
        public double Salary { get; set; }//float
        public int? Age { get; set; }
    }
}
