using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class OrderInList
    {
        public int? DeliveryId { get; set; }
        public int OrderId { get; set; }
        public OrderType Type { get; set; }
        public double AirDistance { get; set; }
        public OrderStatus? OrderStatus { get; set; }
        public ScheduleStatus ScheduleStatus { get; set; }
        public TimeSpan TimeRemaining { get; set; }
        public TimeSpan TimeUntilCompletion { get; set; }
        public int DeliveriesCount { get; set; }
        public string? CustomerName { get; set; }

    }
}
