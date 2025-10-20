using Graduate.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Graduate.Infrastructure.Migrations.Persistence
{
    public class TechinicalJobConfiguration : IEntityTypeConfiguration<TechinicalJob>
    {
        public void Configure(EntityTypeBuilder<TechinicalJob> builder)
        {
            builder.HasIndex(x => x.Id).IsUnique();
            builder.Property(x => x.JobHours)
                .HasPrecision(18, 4);
            builder.Property(x => x.TotalCoast)
              .HasPrecision(18, 4);
            
        }
    }
}
