using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF03.Models
{
    internal class Stud_Course
    {
        public int Stud_ID { get; set; }
        public int Course_ID { get; set; }
        public decimal Grade { get; set; }

        // Navigation
        public Student Students { get; set; }
        public Course Courses { get; set; }
    }
}
