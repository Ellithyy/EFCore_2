using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C44_G02_EF03.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace C44_G02_EF03.Configurations
{
    internal class Stud_CourseConfiguration : IEntityTypeConfiguration<Stud_Course>
    {
        public void Configure(EntityTypeBuilder<Stud_Course> builder)
        {
            builder.HasKey(sc => new { sc.Stud_ID, sc.Course_ID });

            builder.HasOne(sc => sc.Students)
                   .WithMany(s => s.Stud_Courses)
                   .HasForeignKey(sc => sc.Stud_ID);

            builder.HasOne(sc => sc.Courses)
                   .WithMany(c => c.Stud_Courses)
                   .HasForeignKey(sc => sc.Course_ID);
        }
    }
}
