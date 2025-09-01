using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.models
{
    public  class Course_Inst
    {
        [ForeignKey(nameof(InstructorCourse))]
        public int inst_ID { get; set; }
        public virtual Instructor InstructorCourse { get; set; }=null!;


        [ForeignKey(nameof(CourseInstrutor))]
        public int Course_ID { get; set; }
        public virtual Course CourseInstrutor { get; set; } = null!;

        [Range(1,10)]
        public int? evaluate { get; set; }
    }
}
