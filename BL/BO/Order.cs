namespace BO
{
    public class Order
    {
        public int Id { get; set; }

        // Order details
        public OrderType Type { get; set; }
        public string? Description { get; set; }
        public string Address { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double AerialDistance { get; set; }

        // Customer
        public string CustomerName { get; set; } = "";
        public string CustomerPhone { get; set; } = "";

        // Package
        public double Volume { get; set; }
        public double Weight { get; set; }
        public bool IsHot { get; set; }

        // Status
        public OrderStatus OrderStatus { get; set; }
        public ScheduleStatus ScheduleStatus { get; set; }

        // Times
        public DateTime CreatedAt { get; set; }
        public TimeSpan TimeRemaining { get; set; }
        public DateTime? ExpectedDeliveryTime { get; set; }
        public DateTime? ActualDeliveryTime { get; set; }

        // Courier linkage
        public int? CourierId { get; set; }
        public DateTime? StartDeliveryTime { get; set; }
        public DateTime? EndDeliveryTime { get; set; }

        // History (optional)
        public List<DeliveryPerOrderInList>? Deliveries { get; set; }
    }
}
