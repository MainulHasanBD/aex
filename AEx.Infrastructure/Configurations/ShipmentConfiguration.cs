using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AEx.Domain.Aggregates;

namespace AEx.Infrastructure.Configurations
{
    public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
    {
        public void Configure(EntityTypeBuilder<Shipment> builder)
        {
            builder.ToTable("Shipments");
            
            builder.HasKey(s => s.Id);
            
            builder.Property(s => s.TrackingNumber)
                .IsRequired()
                .HasMaxLength(50);
            
            builder.HasIndex(s => s.TrackingNumber)
                .IsUnique();
            
            builder.Property(s => s.OriginAddress)
                .IsRequired()
                .HasMaxLength(500);
            
            builder.Property(s => s.DestinationAddress)
                .IsRequired()
                .HasMaxLength(500);
            
            builder.Property(s => s.TotalWeight)
                .HasPrecision(10, 2);
            
            builder.Property(s => s.TotalCost)
                .HasPrecision(18, 2);
            
            builder.HasOne(s => s.Customer)
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasMany(s => s.Packages)
                .WithOne(p => p.Shipment)
                .HasForeignKey(p => p.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.Property(s => s.IsDeleted)
                .HasDefaultValue(false);
        }
    }
}
