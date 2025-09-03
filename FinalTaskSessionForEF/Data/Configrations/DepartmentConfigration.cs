using FinalTaskSessionForEF.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace FinalTaskSessionForEF.Data.Configrations
{
    internal class DepartmentConfigration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasIndex(x => x.Name).IsUnique();
              builder.HasOne(d => d.HeadOfDepartment)
                .WithOne(i => i.Manage)
                .HasForeignKey<Department>(d => d.HeadOfDepartmentId)       
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
