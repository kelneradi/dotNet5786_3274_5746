using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class ClosedDeliveryInList
    {
        public int DeliveryId { get; set; }
        public int OrderId { get; set; }
        public OrderType OrderType { get; set; }
        public string Address { get; set; } = " ";
        public ShippingType ShippingType { get; set; }
        public double? Distance { get; set; }
        public TimeSpan EndTime { get; set; }
        public DeliveryCompletionType? CompletionType { get; set; }
    }
}
