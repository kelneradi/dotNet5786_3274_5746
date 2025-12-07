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

 public enum OrderType
 {
    Drinks,
    Sandwiches,
    Desserts,
    Salads,
    Pastries
 }
// Transaction status in terms of execution
 public enum OrderStatus
 {
    Open = 0,
    InProgress = 1,
    Closed = 2
 }

 // Status in terms of schedule
 public enum ScheduleStatus
{
    OnTime = 0,
    AtRisk = 1,
    Delayed = 2
 }
 // For a request for a list of orders – select a field for filtering/sorting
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

 public enum ClosedDeliverySortBy
 {
    OrderId,
    CompletionType,
    OrderType,
    EndTime
    }



    public enum OpenOrderSortBy
    {
        OrderId,
        OrderType,
        Distance,
        AirDistance,
        ScheduleStatus
    }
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
