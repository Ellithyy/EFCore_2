using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G02_EF03.Models
{
    internal class Student
    {
        public int ID { get; set; }
        public string FName { get; set; } = null!;
        public string LName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public int Age { get; set; }

        // Foreign Key
        public int DeptId { get; set; }

        // Navigation
        public Department Departments { get; set; }
        public ICollection<Stud_Course> Stud_Courses { get; set; } = new HashSet<Stud_Course>();

    }
}
