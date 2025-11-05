namespace DO;

public enum DeliveryShippingType
{
    Car,
    Bike,
    Foot,
    Bicycle,
}
 public enum DeliveryStatus
{
    Completed,
    Canceled,
    Failed,
    OrdererWasNotFound,
    OrdererRefusedToAccept
}
public record Delivery
(
    int Id,
    int OrderId,
    int CourierId,
    DeliveryShippingType Type,
    double? CurrentDistance = null,
    DateTime? StartDelivery = null,
    DateTime? EndDelivery = null
);


    
