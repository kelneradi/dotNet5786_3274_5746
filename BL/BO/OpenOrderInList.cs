using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class OpenOrderInList
    {
        public int CourierId { get; set; }
        public int OrderId { get; set; }
        public OrderType OrderType { get; set; }
        public double Weight { get; set; }
        public double Volume { get; set; }
        public bool IsHot { get; set; }
        public string Address { get; set; } = " ";
        public double AirDistance { get; set; }
        public double Distance { get; set; }
        public TimeSpan time { get; set; }
        public ScheduleStatus ScheduleStatus { get; set; }
        public TimeSpan EstimatedDeliveryTime { get; set; }
        public DateTime MaximumDeliveryTime { get; set; }
    }   
}
