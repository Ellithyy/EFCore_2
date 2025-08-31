using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF03.Models
{
    internal class Course_inst
    {
        public int Inst_ID { get; set; }
        public int Course_ID { get; set; }
        public string Evaluate { get; set; } = null!;

        // Navigation
        public Instructor Instructors { get; set; }
        public Course Courses { get; set; }
    }
}
