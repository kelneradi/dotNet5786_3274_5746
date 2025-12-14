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

}
