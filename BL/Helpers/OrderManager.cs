using DalApi;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BL.Helpers
{
    internal static class OrderManager
    {
        internal static ObserverManager Observers = new(); // ⭐ stage 5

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
            var deliveries = _dal.Delivery.ReadAll()
                .Where(d => d.OrderId == order.Id)
                .OrderByDescending(d => d.StartDelivery)
                .ToList();

            if (!deliveries.Any())
                return BO.OrderStatus.Open;

            var last = deliveries.First();

            if (last.EndDelivery == null)
                return BO.OrderStatus.InProgress;

            return last.CompletionType switch
            {
                DO.DeliveryCompletionType.Provided => BO.OrderStatus.Delivered,
                DO.DeliveryCompletionType.Cancelled => BO.OrderStatus.Cancelled,
                _ => BO.OrderStatus.Open
            };
        }
        internal static BO.ScheduleStatus ComputeScheduleStatus(DO.Order order)
        {
            var cfg = AdminManager.GetConfig();
            var now = AdminManager.Now;
            var diff = now - order.CreatedAt;

            if (diff <= cfg.RiskTime)
                return BO.ScheduleStatus.OnTime;

            if (diff <= cfg.MaxDeliveryTime)
                return BO.ScheduleStatus.InRisk;

            return BO.ScheduleStatus.Late;
        }

        internal static int[] GetOrderSummary(int requesterId)
        {
            if (!AdminManager.IsAdmin(requesterId))
                throw new BO.BLUnauthorizedException("Only admin can view order summary.");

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
            if (!AdminManager.IsAdmin(requesterId))
                throw new BO.BLUnauthorizedException("Only admin can view all orders.");

            var cfg = AdminManager.GetConfig();
            var now = AdminManager.Now;

            var orders = _dal.Order.ReadAll().ToList();
            var deliveries = _dal.Delivery.ReadAll().ToList();

            var lastDelivery =
                deliveries.GroupBy(d => d.OrderId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.OrderByDescending(x => x.StartDelivery).FirstOrDefault()
                    );

            var list =
                from o in orders
                let last = lastDelivery.TryGetValue(o.Id, out var ld) ? ld : null
                let status = ComputeOrderStatus(o)
                let deadline = o.CreatedAt + cfg.MaxDeliveryTime        
                let airDistance = ComputeAirDistance(o)                  
                                                                         
                let rawTimeRemaining =
                    (status == BO.OrderStatus.Delivered && last?.EndDelivery != null)
                        ? TimeSpan.Zero
                        : deadline - now
                let timeRemaining = rawTimeRemaining < TimeSpan.Zero
                        ? TimeSpan.Zero
                        : rawTimeRemaining
                
                let timeUntilCompletion =
                    (last?.EndDelivery is DateTime end)
                        ? end - o.CreatedAt
                        : cfg.MaxDeliveryTime
                select new BO.OrderInList
                {
                    DeliveryId = last?.Id,
                    OrderId = o.Id,
                    CustomerName = o.CustomerName,
                    Type = (BO.OrderType)(int)o.Type,
                    AirDistance = airDistance,
                    OrderStatus = status,
                    ScheduleStatus = ComputeScheduleStatus(o),
                    TimeRemaining = timeRemaining,
                    TimeUntilCompletion = timeUntilCompletion,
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
        /// <summary>
        /// Converts Data Objects (Delivery and Order) into a Business Object representing an order in progress.
        /// Used to populate the courier's active mission dashboard.
        /// </summary>
       
        internal static BO.OrderInProgress ToInProgressBO(DO.Delivery d, DO.Order o)
        {
            var cfg = AdminManager.GetConfig();
            var now = AdminManager.Now;

            return new BO.OrderInProgress
            {
                DeliveryId = d.Id,
                OrderId = o.Id,
                OrdererName = o.CustomerName,
                Address = o.Address,
                ScheduleStatus = ComputeScheduleStatus(o),

                ShippingType = (BO.ShippingType)(int)d.ShippingType,


                Type = (BO.OrderType)(int)o.Type,
                DeliveryStart = d.StartDelivery,
                AirDistance = ComputeAirDistance(o),
                time = (o.CreatedAt + cfg.MaxDeliveryTime) - now > TimeSpan.Zero
                       ? (o.CreatedAt + cfg.MaxDeliveryTime) - now
                       : TimeSpan.Zero
            };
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
                ?? throw new BO.BLNotFoundException($"Order {orderId} not found.");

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
            if (string.IsNullOrWhiteSpace(o.Address))
                throw new BO.InvalidInputException("Address cannot be empty.");

            if (!IsValidPhone(o.CustomerPhone))
                throw new BO.InvalidInputException("Invalid phone.");


            _dal.Order.Create(ToDO(o));
            Observers.NotifyListUpdated(); //stage 5

        }


        internal static void UpdateOrder(int requesterId, BO.Order o)
        {
            var existing = _dal.Order.Read(o.Id)
                ?? throw new BO.BLNotFoundException($"Order {o.Id} not found.");

            o.CreatedAt = existing.CreatedAt;
            _dal.Order.Update(ToDO(o));
            Observers.NotifyItemUpdated(o.Id);// stage 5
            Observers.NotifyListUpdated();// stage 5
        }
        internal static void CancelOrder(int requesterId, int orderId)
        {
            var o = _dal.Order.Read(orderId)
                ?? throw new BO.BLNotFoundException($"Order {orderId} not found.");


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
            Observers.NotifyItemUpdated(orderId);// stage 5
            Observers.NotifyListUpdated();// stage 5
        }
        internal static void DeleteOrder(int requesterId, int orderId)
        {
            var order = _dal.Order.Read(orderId)
                ?? throw new BO.BLNotFoundException($"Order {orderId} not found.");

            bool hasDeliveries = _dal.Delivery.ReadAll().Any(d => d.OrderId == orderId);
            if (hasDeliveries)
                throw new BO.InvalidInputException("Cannot delete an order that has deliveries.");

            _dal.Order.Delete(orderId);
            Observers.NotifyItemUpdated(orderId);// stage 5
            Observers.NotifyListUpdated();// stage 5
           
        }
        internal static void CompleteDelivery(int requesterId, int courierId, int deliveryId)
        {
            var d = _dal.Delivery.Read(deliveryId)
                ?? throw new BO.BLNotFoundException($"Delivery {deliveryId} not found.");

            if (d.CourierId != courierId)
                throw new BO.BLUnauthorizedException("Courier is not authorized for this delivery.");

            _dal.Delivery.Update(d with
            {
                EndDelivery = DateTime.Now,
                CompletionType = DO.DeliveryCompletionType.Provided
            });
            var orderId = d.OrderId;// stage 5

            Observers.NotifyItemUpdated(orderId);// stage 5
            Observers.NotifyListUpdated();// stage 5

        }
        internal static void SelectOrderForDelivery(int requesterId, int courierId, int orderId)
        {
            
            var o = _dal.Order.Read(orderId)
                ?? throw new BO.BLNotFoundException($"Order {orderId} not found.");

           
            bool active = _dal.Delivery.ReadAll()
                .Any(d => d.OrderId == orderId && d.EndDelivery == null);

            if (orderHasActiveDelivery)
                throw new BO.InvalidInputException("Order already has an active delivery.");

            
            _dal.Delivery.Create(new DO.Delivery
            {
                OrderId = orderId,
                CourierId = courierId,
                StartDelivery = DateTime.Now,
                EndDelivery = null,
                CompletionType = null
            });

            
            Observers.NotifyListUpdated();

            
            Observers.NotifyItemUpdated(orderId);

            
            CourierManager.Observers.NotifyItemUpdated(courierId);
        }
        internal static IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveriesForCourier(int requesterId, int courierId, BO.OrderType? typeFilter, BO.ClosedDeliverySortBy? sort)
        {
            var deliveries = _dal.Delivery.ReadAll().Where(d => d.CourierId == courierId && d.EndDelivery != null).ToList();
            var orders = _dal.Order.ReadAll().ToList();

            var query = from d in deliveries
                        join o in orders on d.OrderId equals o.Id
                        select new BO.ClosedDeliveryInList
                        {
                            DeliveryId = d.Id,
                            OrderId = o.Id,
                            OrderType = (BO.OrderType)(int)o.Type,
                            Address = o.Address,
                            ShippingType = (BO.ShippingType)(int)d.ShippingType,
                            Distance = ComputeAirDistance(o),
                            EndTime = d.EndDelivery.HasValue ? d.EndDelivery.Value - d.StartDelivery : TimeSpan.Zero,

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
            var cfg = AdminManager.GetConfig();
            var now = AdminManager.Now;

            var courier = _dal.Courier.Read(courierId)
                ?? throw new BO.InvalidInputException("Courier not found");

            var orders = _dal.Order.ReadAll().ToList();
            var deliveries = _dal.Delivery.ReadAll().ToList();

            var openOrders =
                from o in orders
                let status = ComputeOrderStatus(o)
                let hasActiveDelivery = deliveries.Any(d => d.OrderId == o.Id && d.EndDelivery == null)
                where status == BO.OrderStatus.Open && !hasActiveDelivery
                select o;

            double courierMax = (double)(courier.MaximumPersonalDistanceForDelivery ?? (double)cfg.MaxRange);

            double companyMax = (double)cfg.MaxRange;

            double maxDistance = Math.Min(courierMax, companyMax);


            var list =
                from o in openOrders
                let airDistance = ComputeAirDistance(o)
                where airDistance <= maxDistance
                let speed = GetCourierSpeedKmPerHour(courier, cfg)
                let etaHours = speed <= 0 ? 0 : airDistance / speed
                let estimatedDeliveryTime = TimeSpan.FromHours(etaHours)
                let maximumDeliveryTime = o.CreatedAt + cfg.MaxDeliveryTime
                let rawTimeLeft = maximumDeliveryTime - now
                let timeLeft = rawTimeLeft < TimeSpan.Zero ? TimeSpan.Zero : rawTimeLeft
                select new BO.OpenOrderInList
                {
                    CourierId = courierId,
                    OrderId = o.Id,
                    OrderType = (BO.OrderType)(int)o.Type,
                    Weight = o.Weight,
                    Volume = o.Volume,
                    IsHot = o.IsHot,
                    Address = o.Address,
                    AirDistance = airDistance,
                    Distance = airDistance,
                    time = timeLeft,
                    ScheduleStatus = ComputeScheduleStatus(o),
                    EstimatedDeliveryTime = estimatedDeliveryTime,
                    MaximumDeliveryTime = maximumDeliveryTime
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


        private static double ComputeAirDistance(DO.Order o)
        {
            var cfg = AdminManager.GetConfig();

            double companyLat = cfg.Latitude;
            double companyLon = cfg.Longitude;

            double orderLat = Convert.ToDouble(o.Latitude);
            double orderLon = Convert.ToDouble(o.Longitude);

            return DistanceInKm(
                companyLat, companyLon,
                orderLat, orderLon);
        }

        private static double DistanceInKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371.0; 

            double dLat = DegreesToRadians(lat2 - lat1);
            double dLon = DegreesToRadians(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }
        private static double DegreesToRadians(double deg) => deg * Math.PI / 180.0;

        private static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            var digits = new string(phone.Where(char.IsDigit).ToArray());

            return digits.Length >= 9 && digits.Length <= 10;
        }

        private static double GetCourierSpeedKmPerHour(DO.Courier courier, BO.Config cfg)
        {
            return courier.ShippingType switch
            {
                DO.ShippingType.Car => cfg.AvgSpeedCar,
                DO.ShippingType.Motorcycle => cfg.AvgSpeedMoto,
                DO.ShippingType.Bike => cfg.AvgSpeedBike,
                DO.ShippingType.Foot => cfg.AvgSpeedWalk,
                _ => cfg.AvgSpeedWalk
            };
        }



    }
}
