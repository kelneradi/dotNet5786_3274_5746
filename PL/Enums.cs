using System;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

namespace PL
{
    
    public static class Enums
    {
        public enum ListType { None, Deliveries, Orders, Couriers }
    }
    public static class ShippingTypeSource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.ShippingType)).Cast<BO.ShippingType>();
    }

    internal class OrderStatusCollection : IEnumerable
    {
        static readonly IEnumerable<BO.OrderStatus> s_statuses =
            (Enum.GetValues(typeof(BO.OrderStatus)) as IEnumerable<BO.OrderStatus>)!;

        public IEnumerator GetEnumerator() => s_statuses.GetEnumerator();
    }

    public static class DeliveryCompletionTypeSource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.DeliveryCompletionType)).Cast<BO.DeliveryCompletionType>();
    }

    public static class OrderTypeSource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.OrderType)).Cast<BO.OrderType>();
    }

    public static class ScheduleStatusSource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.ScheduleStatus)).Cast<BO.ScheduleStatus>();
    }

    public static class UserRoleSource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.UserRole)).Cast<BO.UserRole>();
    }

    public static class CourierListSortBySource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.CourierListSortBy)).Cast<BO.CourierListSortBy>();
    }

    public static class OrderInListPropertySource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.OrderInListProperty)).Cast<BO.OrderInListProperty>();
    }

    public static class OpenOrderSortBySource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.OpenOrderSortBy)).Cast<BO.OpenOrderSortBy>();
    }

    public static class ClosedDeliverySortBySource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.ClosedDeliverySortBy)).Cast<BO.ClosedDeliverySortBy>();
    }
}