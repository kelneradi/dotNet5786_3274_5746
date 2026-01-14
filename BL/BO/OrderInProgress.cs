using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class OrderInProgress
    {
      
            public int DeliveryId { get; set; }
            public int OrderId { get; set; }
            public OrderType Type { get; set; }
            public string? Description { get; set; }
            public string Address { get; set; } = " ";
            public double AirDistance { get; set; }
            public double? Distance { get; set; }
            public string OrdererName { get; set; } = " ";
            public string OrdererPhone { get; set; } = " ";
            public DateTime OpenOrder { get; set; }
            public DateTime DeliveryStart { get; set; }
            public DateTime? DeliveryFinish { get; set; }
            public DateTime? EstimatedDeliveryTime { get; set; }
            public DateTime MaximumDeliveryTime { get; set; }
            public OrderStatus Status { get; set; }
            public ScheduleStatus ScheduleStatus { get; set; }
            public TimeSpan time { get; set; }
            public ShippingType ShippingType { get; set; }





    }
}
