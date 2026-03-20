using AEx.Domain.Entities;

namespace AEx.Domain.Aggregates
{
    public class Customer : BaseEntity
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string? TaxId { get; set; }
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
    }
}
