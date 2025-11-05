namespace DO;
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


    
