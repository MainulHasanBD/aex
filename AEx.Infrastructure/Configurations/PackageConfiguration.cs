using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AEx.Domain.Aggregates;

namespace AEx.Infrastructure.Configurations
{
    public class PackageConfiguration : IEntityTypeConfiguration<Package>
    {
        public void Configure(EntityTypeBuilder<Package> builder)
        {
            builder.ToTable("Packages");
            
            builder.HasKey(p => p.Id);
            
            builder.Property(p => p.PackageNumber)
                .IsRequired()
                .HasMaxLength(50);
            
            builder.Property(p => p.Weight)
                .HasPrecision(10, 2);
            
            builder.Property(p => p.Length)
                .HasPrecision(10, 2);
            
            builder.Property(p => p.Width)
                .HasPrecision(10, 2);
            
            builder.Property(p => p.Height)
                .HasPrecision(10, 2);
            
            builder.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(500);
            
            builder.HasOne(p => p.Shipment)
                .WithMany(s => s.Packages)
                .HasForeignKey(p => p.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.Property(p => p.IsDeleted)
                .HasDefaultValue(false);
        }
    }
}
