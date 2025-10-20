using Graduate.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Graduate.Infrastructure.Migrations.Persistence
{
    public class TechinicanConfiguration : IEntityTypeConfiguration<Technician>
    {
        public void Configure(EntityTypeBuilder<Technician> builder)
        {
            builder.HasKey(p=>p.Id);

            builder.Property(t => t.SkillDescription)
               .IsRequired()
               .HasMaxLength(500);

            builder.Property(t => t.HourlyRateAtHire)
                   .HasColumnType("decimal(18,2)") 
                   .IsRequired();

            builder.HasOne(t=>t.Job)
                   .WithMany(t=>t.Technicians)
                   .HasForeignKey(t => t.JobId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(t => t.User)
                  .WithOne(u => u.Technician)
                  .HasForeignKey<Technician>(t => t.UserId)
                  .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(t => t.Reviews)
               .WithOne(r => r.Technician) 
               .HasForeignKey(r => r.TechnicianId)
               .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
