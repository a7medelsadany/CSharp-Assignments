using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efcore02.models
{
    public class Course
    {
        public int Id { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }
        public string?  Description { get; set; }
        [ForeignKey(nameof(TopicCourse))]
        public int TopicId { get; set; }
        public  virtual Topic TopicCourse { get; set; } = null!;

    }
}
