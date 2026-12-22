using Clinecal_Managment.Configurations;
using Clinecal_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinecal_Managment.Configurations
{
    public class PatientConfigurations :BaseConfigrations<Patient>, IEntityTypeConfiguration<Patient>
    {
        public new void Configure(EntityTypeBuilder<Patient> builder)
        {
            base.Configure(builder);    
            builder.Property(p => p.FullName).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(p => p.Phone).IsUnique();

            builder.Property(p => p.Email).HasMaxLength(100);
            builder.Property(p => p.Gender).HasConversion<string>().HasMaxLength(10);
        }
    }
}
