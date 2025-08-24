using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02
{
    internal class Stud_Course
    {
        public int stud_ID { get; set; }
        public Student Student { get; set; }


        public int Course_ID { get; set; }
        public Course Course { get; set; }


        [Range(0,100)]
        public int? Grade { get; set; }

    }
}
