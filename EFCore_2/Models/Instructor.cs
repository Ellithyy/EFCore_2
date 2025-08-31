using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace C44_G02_EF03.Models
{
    internal class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; } 
        public decimal Salary { get; set; }
        public string Address { get; set; }
        public decimal HourRateBouns { get; set; }

        // Foreign Key
        public int Dept_ID { get; set; }

        // Navigation
        public Department Department { get; set; }
        public ICollection<Course_inst> Course_Insts { get; set; }
    }
}
