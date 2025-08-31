using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF03.Models
{
    internal class Course
    {
        public int ID { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        // Foreign Key
        public int Top_ID { get; set; }

        // Navigation
        public Topic Topic { get; set; }
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();    
        public ICollection<Course_inst> Course_insts { get; set; } = new HashSet<Course_inst>();
    }
}
