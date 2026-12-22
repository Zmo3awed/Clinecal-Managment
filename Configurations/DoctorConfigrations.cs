using Clinecal_Managment.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinecal_Managment.Configurations
{
    public class DoctorConfigrations : BaseConfigrations<Doctor> , IEntityTypeConfiguration<Doctor>
    {
        public new void Configure(EntityTypeBuilder<Doctor> builder) 
        {
            builder.HasKey(x => x.Id);
            builder.HasOne(c => c.Clinic)
                .WithMany(d => d.Doctors);
            builder.HasIndex(x => x.Email).IsUnique();

            base.Configure(builder);
          
                

        }

    }
}
