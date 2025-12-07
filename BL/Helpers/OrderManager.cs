using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BL.Helpers
{
    internal static class OrderManager
    {
        private static readonly IDal _dal = DalApi.Factory.Get;
        internal static BO.Order ToBO(DO.Order o, List<BO.DeliveryPerOrderInList>? deliveries = null)
        {
            return new BO.Order
            {
                Id = o.Id,
                Type = (BO.OrderType)(int)o.Type,
                Description = o.Description,
                Address = o.Address,
                Latitude = o.Latitude,
                Longitude = o.Longitude,
                AerialDistance = 0,
                CustomerName = o.CustomerName,
                CustomerPhone = o.CustomerPhone,
                Volume = o.Volume,
                Weight = o.Weight,
                IsHot = o.IsHot,
                CreatedAt = o.CreatedAt,
                ExpectedDeliveryTime = null,
                ActualDeliveryTime = DateTime.MinValue,
                OrderStatus = ComputeOrderStatus(o),
                ScheduleStatus = ComputeScheduleStatus(o),
                TimeRemaining = TimeSpan.Zero,
                Deliveries = deliveries
            };
        }
        internal static DO.Order ToDO(BO.Order o)
        {
            return new DO.Order
            {
                Id = o.Id,
                Type = (DO.OrderType)(int)o.Type,
                Description = o.Description,
                Address = o.Address,
                Latitude = o.Latitude,
                Longitude = o.Longitude,
                CustomerName = o.CustomerName,
                CustomerPhone = o.CustomerPhone,
                Volume = o.Volume,
                Weight = o.Weight,
                IsHot = o.IsHot,
                CreatedAt = o.CreatedAt
            };
        }

        private static BO.OrderStatus ComputeOrderStatus(DO.Order order)
        {
            return BO.OrderStatus.Open; 
        }

        private static BO.ScheduleStatus ComputeScheduleStatus(DO.Order order)
        {
            var diff = DateTime.Now - order.CreatedAt;

            if (diff.TotalHours < 1) return BO.ScheduleStatus.OnTime;
            if (diff.TotalHours < 3) return BO.ScheduleStatus.AtRisk;
            return BO.ScheduleStatus.Delayed;
        }
 
        internal static int[] GetOrderSummary(int requesterId)
        {
            var orders = _dal.Order.ReadAll().ToList();

            var statuses = Enum.GetValues(typeof(BO.OrderStatus)).Cast<BO.OrderStatus>().ToList();
            var schedules = Enum.GetValues(typeof(BO.ScheduleStatus)).Cast<BO.ScheduleStatus>().ToList();

            int[] arr = new int[statuses.Count * schedules.Count];

            var groups =
                from o in orders
                let s = ComputeOrderStatus(o)
                let t = ComputeScheduleStatus(o)
                group o by new { s, t };

            foreach (var g in groups)
            {
                int si = statuses.IndexOf(g.Key.s);
                int ti = schedules.IndexOf(g.Key.t);

                arr[si * schedules.Count + ti] = g.Count();
            }
            return arr;
        }

        internal static IEnumerable<BO.OrderInList> GetOrderList(
            int requesterId,
            BO.OrderInListProperty? filterBy,
            object? filterValue,
            BO.OrderInListProperty? sortBy)
        {
            var orders = _dal.Order.ReadAll().ToList();
            var deliveries = _dal.Delivery.ReadAll().ToList();

            var lastDelivery =
                deliveries.GroupBy(d => d.OrderId)
                    .ToDictionary(g => g.Key, g =>
                        g.OrderByDescending(x => x.StartDelivery).FirstOrDefault());

            var list =
                from o in orders
                let last = lastDelivery.ContainsKey(o.Id) ? lastDelivery[o.Id] : null
                select new BO.OrderInList
                {
                    DeliveryId = last?.Id,
                    OrderId = o.Id,
                    Type = (BO.OrderType)(int)o.Type,
                    AirDistance = 0,
                    OrderStatus = ComputeOrderStatus(o),
                    ScheduleStatus = ComputeScheduleStatus(o),
                    TimeRemaining = TimeSpan.Zero,
                    TimeUntilCompletion = TimeSpan.Zero,
                    DeliveriesCount = deliveries.Count(d => d.OrderId == o.Id)
                };

            if (filterBy != null && filterValue != null)
                list = ApplyFilter(list, filterBy.Value, filterValue);

            if (sortBy != null)
                list = ApplySort(list, sortBy.Value);
            else
                list = list.OrderBy(o => o.OrderStatus);

            return list;
        }

        private static IEnumerable<BO.OrderInList> ApplyFilter(
            IEnumerable<BO.OrderInList> list, BO.OrderInListProperty p, object value)
        {
            return p switch
            {
                BO.OrderInListProperty.OrderId =>
                    list.Where(x => x.OrderId == (int)value),

                BO.OrderInListProperty.OrderType =>
                    list.Where(x => x.Type == (BO.OrderType)value),

                BO.OrderInListProperty.OrderStatus =>
                    list.Where(x => x.OrderStatus == (BO.OrderStatus)value),

                BO.OrderInListProperty.ScheduleStatus =>
                    list.Where(x => x.ScheduleStatus == (BO.ScheduleStatus)value),

                _ => list
            };
        }

        private static IEnumerable<BO.OrderInList> ApplySort(
            IEnumerable<BO.OrderInList> list, BO.OrderInListProperty p)
        {
            return p switch
            {
                BO.OrderInListProperty.OrderId => list.OrderBy(x => x.OrderId),
                BO.OrderInListProperty.OrderType => list.OrderBy(x => x.Type),
                BO.OrderInListProperty.AirDistance => list.OrderBy(x => x.AirDistance),
                BO.OrderInListProperty.OrderStatus => list.OrderBy(x => x.OrderStatus),
                BO.OrderInListProperty.ScheduleStatus => list.OrderBy(x => x.ScheduleStatus),
                BO.OrderInListProperty.DeliveriesCount => list.OrderBy(x => x.DeliveriesCount),
                _ => list
            };
        }
        internal static BO.Order GetOrder(int requesterId, int orderId)
        {
            var o = _dal.Order.Read(orderId)
                ?? throw new Exception("Order not found");

            var del =
                _dal.Delivery.ReadAll()
                    .Where(d => d.OrderId == orderId)
                    .Select(ToDeliveryBO)
                    .ToList();

            return ToBO(o, del);
        }

        private static BO.DeliveryPerOrderInList ToDeliveryBO(DO.Delivery d)
        {
            return new BO.DeliveryPerOrderInList
            {
                DeliveryId = d.Id,
                CourierId = d.CourierId,
                CourierName = "",
                ShippingType = (BO.ShippingType)(int)d.ShippingType!,
                StartDeliveryTime = d.StartDelivery,
                CompletionType = (BO.DeliveryCompletionType?)d.CompletionType,
                EndDeliveryTime = d.EndDelivery
            };
        }      
        internal static void AddOrder(int requesterId, BO.Order o)
        {
            _dal.Order.Create(ToDO(o));
        }

        internal static void UpdateOrder(int requesterId, BO.Order o)
        {
            var existing = _dal.Order.Read(o.Id)
                ?? throw new Exception("Order not found");

            o.CreatedAt = existing.CreatedAt;

            _dal.Order.Update(ToDO(o));
        }
        internal static void CancelOrder(int requesterId, int orderId)
        {
            var o = _dal.Order.Read(orderId)
                ?? throw new Exception("Order not found");

            var list = _dal.Delivery.ReadAll()
                .Where(d => d.OrderId == orderId)
                .OrderByDescending(d => d.StartDelivery)
                .ToList();

            var now = DateTime.Now;

            if (!list.Any())
            {
                _dal.Delivery.Create(new DO.Delivery
                {
                    OrderId = orderId,
                    CourierId = 0,
                    StartDelivery = now,
                    EndDelivery = now,
                    CompletionType = DO.DeliveryCompletionType.Cancelled
                });
            }
            else
            {
                var last = list.First();

                _dal.Delivery.Update(last with
                {
                    EndDelivery = now,
                    CompletionType = DO.DeliveryCompletionType.Cancelled
                });
            }
        }
        internal static void DeleteOrder(int requesterId, int orderId)
        {
            
            var order = _dal.Order.Read(orderId)
                ?? throw new Exception("Order not found");

            
            bool hasDeliveries = _dal.Delivery.ReadAll()
                .Any(d => d.OrderId == orderId);

            if (hasDeliveries)
                throw new Exception("Cannot delete an order that has deliveries");

            _dal.Order.Delete(orderId);
        }
        internal static void CompleteDelivery(int requesterId, int courierId, int deliveryId)
        {
            var d = _dal.Delivery.Read(deliveryId)
                ?? throw new Exception("Delivery not found");

            if (d.CourierId != courierId)
                throw new Exception("Not authorized");

            _dal.Delivery.Update(d with
            {
                EndDelivery = DateTime.Now,
                CompletionType = DO.DeliveryCompletionType.Provided
            });
        }
        internal static void SelectOrderForDelivery(int requesterId, int courierId, int orderId)
        {
            var o = _dal.Order.Read(orderId)
                ?? throw new Exception("Order not found");

            bool active = _dal.Delivery.ReadAll()
                .Any(d => d.OrderId == orderId && d.EndDelivery == null);

            if (active)
                throw new Exception("Order already active");

            _dal.Delivery.Create(new DO.Delivery
            {
                OrderId = orderId,
                CourierId = courierId,
                StartDelivery = DateTime.Now,
                EndDelivery = null,
                CompletionType = null
            });
        }
        internal static IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveriesForCourier(
            int requesterId,
            int courierId,
            BO.OrderType? typeFilter,
            BO.ClosedDeliverySortBy? sort)
        {
            var deliveries =
                _dal.Delivery.ReadAll()
                    .Where(d => d.CourierId == courierId && d.EndDelivery != null)
                    .ToList();

            var orders = _dal.Order.ReadAll().ToList();

            var query =
                from d in deliveries
                join o in orders on d.OrderId equals o.Id
                select new BO.ClosedDeliveryInList
                {
                    DeliveryId = d.Id,
                    OrderId = o.Id,
                    OrderType = (BO.OrderType)(int)o.Type,
                    Address = o.Address,
                    ShippingType = (BO.ShippingType)(int)d.ShippingType!,
                    Distance = null,
                    EndTime = (d.EndDelivery!.Value - d.StartDelivery),
                    CompletionType = (BO.DeliveryCompletionType?)d.CompletionType
                };

            if (typeFilter != null)
                query = query.Where(x => x.OrderType == typeFilter);

            if (sort != null)
            {
                query = sort.Value switch
                {
                    BO.ClosedDeliverySortBy.OrderId =>
                        query.OrderBy(o => o.OrderId),

                    BO.ClosedDeliverySortBy.OrderType =>
                        query.OrderBy(o => o.OrderType),

                    BO.ClosedDeliverySortBy.EndTime =>
                        query.OrderBy(o => o.EndTime),

                    BO.ClosedDeliverySortBy.CompletionType =>
                        query.OrderBy(o => o.CompletionType),

                    _ => query
                };
            }

            return query.ToList();
        }

        internal static IEnumerable<BO.OpenOrderInList> GetOpenOrdersForCourier(
            int requesterId,
            int courierId,
            BO.OrderType? typeFilter,
            BO.OpenOrderSortBy? sort)
        {
            var orders = _dal.Order.ReadAll().ToList();
            var deliveries = _dal.Delivery.ReadAll().ToList();

            var openOrders =
                from o in orders
                let active = deliveries.Any(d => d.OrderId == o.Id && d.EndDelivery == null)
                where !active
                select o;

            var list =
                from o in openOrders
                select new BO.OpenOrderInList
                {
                    CourierId = courierId,
                    OrderId = o.Id,
                    OrderType = (BO.OrderType)(int)o.Type,
                    Weight = o.Weight,
                    Volume = o.Volume,
                    IsHot = o.IsHot,
                    Address = o.Address,
                    AirDistance = 0,
                    Distance = 0,
                    time = TimeSpan.Zero,
                    ScheduleStatus = ComputeScheduleStatus(o),
                    EstimatedDeliveryTime = TimeSpan.Zero,
                    MaximumDeliveryTime = DateTime.Now
                };

            if (typeFilter != null)
                list = list.Where(x => x.OrderType == typeFilter);

            if (sort != null)
            {
                list = sort.Value switch
                {
                    BO.OpenOrderSortBy.OrderId => list.OrderBy(o => o.OrderId),
                    BO.OpenOrderSortBy.OrderType => list.OrderBy(o => o.OrderType),
                    BO.OpenOrderSortBy.Distance => list.OrderBy(o => o.Distance),
                    BO.OpenOrderSortBy.AirDistance => list.OrderBy(o => o.AirDistance),
                    BO.OpenOrderSortBy.ScheduleStatus => list.OrderBy(o => o.ScheduleStatus),

                    _ => list
                };
            }

            return list.ToList();
        }
    }
}
