using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF03.Models
{
    internal class Department
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!; 
        public int Ins_ID { get; set; }
        public DateTime HiringDate { get; set; }

        // Navigation
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();

        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();
    }
}
