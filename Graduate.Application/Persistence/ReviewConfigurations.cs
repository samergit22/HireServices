using Graduate.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Graduate.Infrastructure.Migrations.Persistence
{
    public class ReviewConfigurations : IEntityTypeConfiguration<Review>
    {
      
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => x.Id).IsUnique();

            builder.HasOne(r => r.Technician)
                   .WithMany(t => t.Reviews)
                   .HasForeignKey(r => r.TechnicianId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(r => r.User)
                 .WithMany(u => u.Reviews) 
                 .HasForeignKey(r => r.UserId)
                 .OnDelete(DeleteBehavior.NoAction); 

            builder.Property(r => r.Comments)
                   .HasMaxLength(1000);
        }
    }
}
