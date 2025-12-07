using DO;

namespace BO;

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

