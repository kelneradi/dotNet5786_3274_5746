using System;


namespace BO
{
    public class Delivery
    {
       public int Id{ get; set; }
       public int OrderId { get; set; }
       public int CourierId{ get; set; }
       public ShippingType ShippingType{ get; set; }
        public DateTime StartDelivery{ get; set; }
        public double? CurrentDistance{ get; set; }
        public DeliveryCompletionType? CompletionType{ get; set; }
        public DateTime? EndDelivery { get; set; }
    }
}
