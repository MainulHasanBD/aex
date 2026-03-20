using AEx.Domain.Entities;

namespace AEx.Domain.Aggregates
{
    public class Shipment : BaseEntity
    {
        public string TrackingNumber { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public ShipmentStatus Status { get; set; } = ShipmentStatus.Pending;
        public string OriginAddress { get; set; } = string.Empty;
        public string DestinationAddress { get; set; } = string.Empty;
        public DateTime EstimatedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public decimal TotalWeight { get; set; }
        public decimal TotalCost { get; set; }
        public string? Notes { get; set; }
        public ICollection<Package> Packages { get; set; } = new List<Package>();
    }

    public enum ShipmentStatus
    {
        Pending,
        PickedUp,
        InTransit,
        OutForDelivery,
        Delivered,
        Cancelled,
        Failed
    }
}
