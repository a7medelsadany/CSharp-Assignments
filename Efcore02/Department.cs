using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly HiringDate { get; set; }

        public int? Ins_Id { get; set; }
        public Instructor instructor { get; set; }

        public ICollection<Student> Students { get; set; }
    }
}
