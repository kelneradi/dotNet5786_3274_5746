using System;
using System.Collections;
using System.Linq;

namespace PL
{
    public static class Enums
    {
        public enum ListType { None, Deliveries, Orders, Couriers }
    }

    public class ShippingTypeSource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.ShippingType));
    }

    public class OrderTypeSource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.OrderType));
    }

    public class ScheduleStatusSource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.ScheduleStatus));
    }

    public class ClosedDeliverySortBySource
    {
        public static IEnumerable GetValues() =>
            Enum.GetValues(typeof(BO.ClosedDeliverySortBy));
    }
}
