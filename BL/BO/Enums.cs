using System;
namespace BO;

public enum ShippingType
{
    Car,
    Motorcycle,
    Bike,
    Foot
}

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
    Desserts,
    Salads,
    Pastries
}