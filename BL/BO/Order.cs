using System;
using System.Collections.Generic;

namespace BO
{
    // Complete order entity
    public class Order
    {
        public int Id { get; set; }
        public OrderType Type { get; set; }
        public string? Description { get; set; }

        public string Address { get; set; } = " ";
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public double AerialDistance { get; set; }

        public string CustomerName { get; set; } = " ";
        public string CustomerPhone { get; set; } = " ";

        public double Volume { get; set; }
        public double Weight { get; set; }
        public bool IsHot { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? ExpectedDeliveryTime { get; set; }
        public DateTime ActualDeliveryTime { get; set; }

        public OrderStatus OrderStatus { get; set; }
        public ScheduleStatus ScheduleStatus { get; set; }

        public TimeSpan TimeRemaining { get; set; }

        public List<DeliveryPerOrderInList>? Deliveries { get; set; }
    }

    // Delivery in the delivery list for the order
    public class DeliveryPerOrderInList
    {
        public int DeliveryId { get; set; }
        public int? CourierId { get; set; }
        public string CourierName { get; set; } = "";
        public ShippingType ShippingType { get; set; }
        public DateTime StartDeliveryTime { get; set; }
        public DeliveryCompletionType? CompletionType { get; set; }
        public DateTime? EndDeliveryTime { get; set; }
    }

    // Order entity in the list 
    public class OrderInList
    {
        public int? DeliveryId { get; set; }
        public int OrderId { get; set; }

        public OrderType Type { get; set; }

        public double AerialDistance { get; set; }

        public OrderStatus OrderStatus { get; set; }
        public ScheduleStatus ScheduleStatus { get; set; }

        public TimeSpan TimeRemaining { get; set; }
        public TimeSpan TimeUntilCompletion { get; set; }

        public int DeliveriesCount { get; set; }
    }

    // Order entity is open in the list for the order selection screen for handling
    public class OpenOrderInList
    {
        public int Id { get; set; }
        public OrderType Type { get; set; }
        public string CustomerName { get; set; } = "";
        public ScheduleStatus ScheduleStatus { get; set; }
        public double AerialDistance { get; set; }
    }

    // Closed shipment entity in the list for the shipment history screen
    public class ClosedDeliveryInList
    {
        public int DeliveryId { get; set; }
        public int OrderId { get; set; }

        public OrderType OrderType { get; set; }
        public string CustomerName { get; set; } = string.Empty;

        public DeliveryCompletionType CompletionType { get; set; }

        public DateTime EndTime { get; set; }
        public ScheduleStatus ScheduleStatus { get; set; }
    }
}
