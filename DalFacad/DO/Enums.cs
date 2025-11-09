namespace DO;

/// <summary>
/// Available transportation methods couriers can use when handling deliveries.
/// </summary>
public enum ShippingType
{
    Car,
    Motorcycle,
    Bike,
    Foot,
    Motorcycle,
}

/// <summary>
/// Possible completion outcomes for a delivery attempt.
/// </summary>
public enum DeliveryCompletionType
{
    Provided,
    Refused,
    Cancelled,
    RequesterNotFound,
    Failed
}

public enum OrderType
{
    Drinks,
    Sandwiches,
    Pastries,
    Desserts
}
