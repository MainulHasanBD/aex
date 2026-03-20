using AEx.Domain.Entities;

namespace AEx.Domain.Aggregates
{
    public class Package : BaseEntity
    {
        public int ShipmentId { get; set; }
        public Shipment? Shipment { get; set; }
        public string PackageNumber { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string Description { get; set; } = string.Empty;
        public PackageType Type { get; set; } = PackageType.Standard;
        public string? SpecialInstructions { get; set; }
    }

    public enum PackageType
    {
        Standard,
        Fragile,
        Hazardous,
        Perishable,
        Document
    }
}
