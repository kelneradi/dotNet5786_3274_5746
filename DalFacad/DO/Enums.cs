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
    Foot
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

/// <summary>
/// Supported categories for customer orders.
/// </summary>
public enum OrderType
{
    Pastries,
    Drinks,
    Salads,
    Sandwiches,
    Pastries,
    Desserts,
    Salads,
    Desserts
}

