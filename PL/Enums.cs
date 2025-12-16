using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PL
{
    public class Enums
    {
        public enum ListType { None, Deliveries, Orders, Couriers }
        IEnumerable<ListType> listTypes = Enum.GetValues(typeof(ListType)).Cast<ListType>();
        internal class ShippingType : IEnumerable
        {
            static readonly IEnumerable<BO.ShippingType> s_enums =
        (Enum.GetValues(typeof(BO.ShippingType)) as IEnumerable<BO.ShippingType>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class DeliveryCompletionType : IEnumerable
        {
            static readonly IEnumerable<BO.DeliveryCompletionType> s_enums =
        (Enum.GetValues(typeof(BO.DeliveryCompletionType)) as IEnumerable<BO.DeliveryCompletionType>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class OrderType : IEnumerable
        {
            static readonly IEnumerable<BO.OrderType> s_enums =
        (Enum.GetValues(typeof(BO.OrderType)) as IEnumerable<BO.OrderType>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class OrderStatus : IEnumerable
        {
            static readonly IEnumerable<BO.OrderStatus> s_enums =
        (Enum.GetValues(typeof(BO.OrderStatus)) as IEnumerable<BO.OrderStatus>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class ScheduleStatus : IEnumerable
        {
            static readonly IEnumerable<BO.ScheduleStatus> s_enums =
        (Enum.GetValues(typeof(BO.ScheduleStatus)) as IEnumerable<BO.ScheduleStatus>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class UserRole : IEnumerable
        {
            static readonly IEnumerable<BO.UserRole> s_enums =
        (Enum.GetValues(typeof(BO.UserRole)) as IEnumerable<BO.UserRole>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class CourierListSortBy : IEnumerable
        {
            static readonly IEnumerable<BO.CourierListSortBy> s_enums =
        (Enum.GetValues(typeof(BO.CourierListSortBy)) as IEnumerable<BO.CourierListSortBy>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class OrderInListProperty : IEnumerable
        {
            static readonly IEnumerable<BO.OrderInListProperty> s_enums =
        (Enum.GetValues(typeof(BO.OrderInListProperty)) as IEnumerable<BO.OrderInListProperty>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class OpenOrderSortBy : IEnumerable
        {
            static readonly IEnumerable<BO.OpenOrderSortBy> s_enums =
        (Enum.GetValues(typeof(BO.OpenOrderSortBy)) as IEnumerable<BO.OpenOrderSortBy>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }
        internal class ClosedDeliverySortBy : IEnumerable
        {
            static readonly IEnumerable<BO.ClosedDeliverySortBy> s_enums =
        (Enum.GetValues(typeof(BO.ClosedDeliverySortBy)) as IEnumerable<BO.ClosedDeliverySortBy>)!;

            public IEnumerator GetEnumerator() => s_enums.GetEnumerator();
        }



    }
}
