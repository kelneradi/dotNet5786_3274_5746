using System;
namespace BO
{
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
    public enum TimeUnit
    {
        Minute,
        Hour,
        Day,
        Month,
        Year
    }

    public enum OrderType
    {
        Drinks,
        Sandwiches,
        Desserts,
        Salads,
        Pastries
    }

    public enum OrderStatus
    {
        Open,
        InProgress,
        Delivered,
        OrdererRefused,
        Cancelled

    }
    public enum ScheduleStatus
    {
        OnTime,
        InRisk,
        Late
    }
    public enum UserRole
    {
        Manager,
        Courier,
    }
    public enum CourierListSortBy
    {
        ByName,
        ByActive,
        ById
    }
    public enum OrderInListProperty
    {
        OrderId,
        OrderType,
        AirDistance,
        OrderStatus,
        ScheduleStatus,
        TimeRemaining,
        TimeUntilCompletion,
        DeliveriesCount
    }
    public enum OpenOrderSortBy
    {
        OrderId,
        OrderType,
        Distance,
        AirDistance,
        ScheduleStatus
    }
    public enum ClosedDeliverySortBy
    {
        OrderId,
        OrderType,
        EndTime,
        CompletionType
    }
    
}