using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AEx.Domain.Aggregates;

namespace AEx.Infrastructure.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");
            
            builder.HasKey(c => c.Id);
            
            builder.Property(c => c.CompanyName)
                .IsRequired()
                .HasMaxLength(200);
            
            builder.Property(c => c.Address)
                .IsRequired()
                .HasMaxLength(500);
            
            builder.Property(c => c.City)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.Property(c => c.State)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.Property(c => c.PostalCode)
                .IsRequired()
                .HasMaxLength(20);
            
            builder.Property(c => c.Country)
                .IsRequired()
                .HasMaxLength(100);
            
            builder.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.Property(c => c.IsDeleted)
                .HasDefaultValue(false);
        }
    }
}
