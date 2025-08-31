using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C44_G02_EF03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace C44_G02_EF03.Configurations
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>

    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.ID);

            builder.HasMany(d => d.Students)
                   .WithOne(s => s.Departments)
                   .HasForeignKey(s => s.DeptId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(d => d.Instructors)
                   .WithOne(i => i.Department)
                   .HasForeignKey(i => i.Dept_ID)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
