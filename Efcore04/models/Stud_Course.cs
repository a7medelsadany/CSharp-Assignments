using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.models
{
    public class Stud_Course
    {
        [ForeignKey(nameof(StudentCourse))]
        public int stud_ID { get; set; }
        public virtual Student StudentCourse { get; set; } = null!;



        [ForeignKey(nameof(CourseStudent))]
        public int Course_ID { get; set; }
        public virtual Course CourseStudent { get; set; }= null!;


        [Range(0,100)]
        public int? Grade { get; set; }

    }
}
