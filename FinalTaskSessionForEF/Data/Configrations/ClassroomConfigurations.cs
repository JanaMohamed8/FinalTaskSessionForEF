using FinalTaskSessionForEF.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalTaskSessionForEF.Data.Configrations
{
    internal class ClassroomConfigurations : IEntityTypeConfiguration<Classroom>
    {
        public void Configure(EntityTypeBuilder<Classroom> builder)
        {
            builder.HasCheckConstraint("Capacity More Than 0", "Capacity > 0");
        }
    }
}
