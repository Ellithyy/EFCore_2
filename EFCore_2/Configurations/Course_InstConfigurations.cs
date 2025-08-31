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
    internal class Course_InstConfiguration : IEntityTypeConfiguration<Course_inst>
    {
        public void Configure(EntityTypeBuilder<Course_inst> builder)
        {
            builder.HasKey(ci => new { ci.Inst_ID, ci.Course_ID });

            builder.HasOne(ci => ci.Instructors)
                   .WithMany(i => i.Course_Insts)
                   .HasForeignKey(ci => ci.Inst_ID);

            builder.HasOne(ci => ci.Courses)
                   .WithMany(c => c.Course_insts)
                   .HasForeignKey(ci => ci.Course_ID);
        }
    }
}
