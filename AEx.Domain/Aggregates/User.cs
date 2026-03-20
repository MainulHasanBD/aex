using AEx.Domain.Entities;

namespace AEx.Domain.Aggregates
{
    public class User : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; } = true;
        public UserRole Role { get; set; } = UserRole.Customer;
    }

    public enum UserRole
    {
        Admin,
        Customer,
        Driver,
        Staff
    }
}
