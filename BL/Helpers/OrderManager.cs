using DalApi;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BO;
using DO;

namespace BL.Helpers
{
    internal static class OrderManager
    {
        private static readonly AsyncMutex s_simulationMutex = new(); // STAGE 7

        internal static ObserverManager Observers = new();// stage 5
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
            List<DO.Delivery> deliveries;
            lock (AdminManager.BlMutex)
            {
                deliveries = _dal.Delivery.ReadAll()
                    .Where(d => d.OrderId == order.Id)
                    .OrderByDescending(d => d.StartDelivery)
                    .ToList();
            }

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

            List<DO.Order> orders;
            lock (AdminManager.BlMutex)
            {
                orders = _dal.Order.ReadAll().ToList();
            }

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
            var now = AdminManager.Now;//we want that time to be according to the time we set in the simulator

            List<DO.Order> orders;
            List<DO.Delivery> deliveries;

            lock (AdminManager.BlMutex)//its take time to read from the dal so we lock it
            {
                orders = _dal.Order.ReadAll().ToList();
                deliveries = _dal.Delivery.ReadAll().ToList();
            }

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

            return list.ToList();
        }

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
            DO.Order? o;
            List<BO.DeliveryPerOrderInList> del;

            lock (AdminManager.BlMutex)
            {
                o = _dal.Order.Read(orderId);
                del = _dal.Delivery.ReadAll()
                    .Where(d => d.OrderId == orderId)
                    .Select(ToDeliveryBO)
                    .ToList();
            }

            if (o == null) throw new BO.BLNotFoundException($"Order {orderId} not found.");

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

        internal static async Task<int> AddOrderAsync(int requesterId, BO.Order order)
        {
            if (!AdminManager.IsAdmin(requesterId))
                throw new BO.BLUnauthorizedException("Only managers can add orders.");

            AdminManager.ThrowOnSimulatorIsRunning();

            var location = await Tools.GetLocationOfAddressAsync(order.Address!);

            if (location != null)
            {
                order.Latitude = location.Value.lat;
                order.Longitude = location.Value.lon;
            }
            else
            {
                throw new BO.InvalidInputException("Address not found on map");
            }

            DO.Order doOrder = OrderManager.ToDO(order);
            int generatedId;

            lock (AdminManager.BlMutex)
            {
                generatedId = _dal.Order.Create(doOrder);
            }

            order.Id = generatedId;
            Observers.NotifyListUpdated();
            return generatedId;
        }

        internal static async Task UpdateOrderAsync(int requesterId, BO.Order o)
        {
            AdminManager.ThrowOnSimulatorIsRunning();

            if (!AdminManager.IsAdmin(requesterId) && requesterId != o.CourierId)
                throw new BO.BLUnauthorizedException("No permission to update this order.");

            DO.Order? existing;
            lock (AdminManager.BlMutex)
            {
                existing = _dal.Order.Read(o.Id);
            }

            if (existing == null)
                throw new BO.BLNotFoundException($"Order {o.Id} not found.");

            o.CreatedAt = existing.CreatedAt;

            if (o.Address != existing.Address)
            {
                var location = await Tools.GetLocationOfAddressAsync(o.Address!);
                if (location != null)
                {
                    o.Latitude = location.Value.lat;
                    o.Longitude = location.Value.lon;
                }
                else throw new BO.InvalidInputException("New address not found on map.");
            }

            lock (AdminManager.BlMutex)
            {
                _dal.Order.Update(ToDO(o));
            }

            Observers.NotifyItemUpdated(o.Id);
            Observers.NotifyListUpdated();
        }

        internal static void CancelOrder(int requesterId, int orderId)
        {
            lock (AdminManager.BlMutex)
            {
                var o = _dal.Order.Read(orderId)
                    ?? throw new BO.BLNotFoundException($"Order {orderId} not found.");

                var list = _dal.Delivery.ReadAll()
                    .Where(d => d.OrderId == orderId)
                    .OrderByDescending(d => d.StartDelivery)
                    .ToList();

                var now = AdminManager.Now;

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
            Observers.NotifyItemUpdated(orderId);
            Observers.NotifyListUpdated();
        }

        internal static void DeleteOrder(int requesterId, int orderId)
        {
            lock (AdminManager.BlMutex)
            {
                var order = _dal.Order.Read(orderId)
                    ?? throw new BO.BLNotFoundException($"Order {orderId} not found.");

                bool hasDeliveries = _dal.Delivery.ReadAll().Any(d => d.OrderId == orderId);
                if (hasDeliveries)
                    throw new BO.InvalidInputException("Cannot delete an order that has deliveries.");

                _dal.Order.Delete(orderId);
            }
            Observers.NotifyItemUpdated(orderId);
            Observers.NotifyListUpdated();
        }

        internal static void CompleteDelivery(int requesterId, int courierId, int deliveryId)
        {
            int orderId;
            lock (AdminManager.BlMutex)
            {
                var d = _dal.Delivery.Read(deliveryId)
                    ?? throw new BO.BLNotFoundException($"Delivery {deliveryId} not found.");

                if (d.CourierId != courierId)
                    throw new BO.BLUnauthorizedException("Courier is not authorized for this delivery.");

                _dal.Delivery.Update(d with
                {
                    EndDelivery = AdminManager.Now,
                    CompletionType = DO.DeliveryCompletionType.Provided
                });
                orderId = d.OrderId;
            }

            Observers.NotifyItemUpdated(orderId);
            Observers.NotifyListUpdated();
        }

        internal static async Task SelectOrderForDeliveryAsync(int requesterId, int courierId, int orderId)
        {
            AdminManager.ThrowOnSimulatorIsRunning();

            DO.Order? orderDO;
            DO.Courier? courierDO;
            lock (AdminManager.BlMutex)
            {
                orderDO = _dal.Order.Read(orderId)
                    ?? throw new BO.BLNotFoundException($"Order {orderId} not found.");
                courierDO = _dal.Courier.Read(courierId)
                    ?? throw new BO.BLNotFoundException($"Courier {courierId} not found.");

                bool orderHasActiveDelivery = _dal.Delivery.ReadAll()
                    .Any(d => d.OrderId == orderId && d.EndDelivery == null);

                if (orderHasActiveDelivery)
                    throw new BO.InvalidInputException("Order already has an active delivery.");
            }

            var config = AdminManager.GetConfig();
            string travelMode = (courierDO.ShippingType == DO.ShippingType.Car ||
                                 courierDO.ShippingType == DO.ShippingType.Motorcycle)
                                 ? "driving" : "walking";

            double? realDistance = await Tools.GetRealDistanceAsync(
                config.Latitude, config.Longitude,
                orderDO.Latitude, orderDO.Longitude,
                travelMode);

            lock (AdminManager.BlMutex)
            {
                _dal.Delivery.Create(new DO.Delivery
                {
                    OrderId = orderId,
                    CourierId = courierId,
                    ShippingType = courierDO.ShippingType,
                    StartDelivery = AdminManager.Now,
                    Distance = realDistance ?? 0,
                    EndDelivery = null,
                    CompletionType = null
                });
            }

            Observers.NotifyItemUpdated(orderId);
            Observers.NotifyListUpdated();
            CourierManager.Observers.NotifyItemUpdated(courierId);
        }

        internal static IEnumerable<BO.ClosedDeliveryInList> GetClosedDeliveriesForCourier(int requesterId, int courierId, BO.OrderType? typeFilter, BO.ClosedDeliverySortBy? sort)
        {
            List<DO.Delivery> deliveries;
            List<DO.Order> orders;

            lock (AdminManager.BlMutex)
            {
                deliveries = _dal.Delivery.ReadAll().Where(d => d.CourierId == courierId && d.EndDelivery != null).ToList();
                orders = _dal.Order.ReadAll().ToList();
            }

            var query = from d in deliveries
                        let o = orders.FirstOrDefault(ord => ord.Id == d.OrderId)
                        where o != null
                        select new BO.ClosedDeliveryInList
                        {
                            DeliveryId = d.Id,
                            OrderId = d.OrderId,
                            OrderType = (BO.OrderType)(int)o.Type,
                            Address = o.Address,
                            ShippingType = (BO.ShippingType)(int)d.ShippingType,
                            Distance = d.Distance,
                            EndTime = d.EndDelivery.HasValue ? d.EndDelivery.Value - d.StartDelivery : TimeSpan.Zero,
                            CompletionType = (BO.DeliveryCompletionType?)d.CompletionType
                        };

            if (typeFilter != null)
                query = query.Where(x => x.OrderType == typeFilter);

            if (sort != null)
            {
                query = sort.Value switch
                {
                    BO.ClosedDeliverySortBy.OrderId => query.OrderBy(o => o.OrderId),
                    BO.ClosedDeliverySortBy.OrderType => query.OrderBy(o => o.OrderType),
                    BO.ClosedDeliverySortBy.EndTime => query.OrderBy(o => o.EndTime),
                    BO.ClosedDeliverySortBy.CompletionType => query.OrderBy(o => o.CompletionType),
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

            DO.Courier courier;
            List<DO.Order> orders;
            List<DO.Delivery> deliveries;

            
            lock (AdminManager.BlMutex)
            {
                courier = _dal.Courier.Read(courierId) ?? throw new BO.InvalidInputException("Courier not found");
                orders = _dal.Order.ReadAll().ToList();
                deliveries = _dal.Delivery.ReadAll().ToList();
            }

            
            double companyMax = cfg.MaxRange > 0 ? (double)cfg.MaxRange : 10000;
            double courierMax = (double)(courier.MaximumPersonalDistanceForDelivery ?? companyMax);
            double maxDistance = Math.Min(courierMax, companyMax);

            
            var list =
                from o in orders
                   
                where typeFilter == null || (BO.OrderType)(int)o.Type == typeFilter

               
                let orderDeliveries = deliveries.Where(d => d.OrderId == o.Id).ToList()

                
                let isProvided = orderDeliveries.Any(d => d.CompletionType == DO.DeliveryCompletionType.Provided)
                let isInProgress = orderDeliveries.Any(d => d.EndDelivery == null)
                where !isProvided && !isInProgress

                //distance calculations
                let airDistance = ComputeAirDistance(o)
                where airDistance <= maxDistance

                //time calculations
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

        private static readonly Random s_rand = new(); // STAGE 7

        private static bool Chance(int percent) =>
            s_rand.Next(100) < percent; // STAGE 7

        private static int RandomBufferMinutes() =>
            s_rand.Next(0, 11); // STAGE 7

        private static double CalcRequiredMinutes(double distanceKm, double speedKmPerHour)
        {
            if (speedKmPerHour <= 0) return double.MaxValue; // STAGE 7
            return (distanceKm / speedKmPerHour) * 60.0;     // STAGE 7
        }

        internal static void PeriodicOrdersUpdate(DateTime oldClock, DateTime newClock)
        {
            if (newClock <= oldClock) return; // STAGE 7

            List<int> changedOrders = new();

            lock (AdminManager.BlMutex) // STAGE 7
            {
                var orders = _dal.Order.ReadAll().ToList();

                foreach (var o in orders)
                {
                    var oldSchedule = ComputeScheduleStatusAt(o, oldClock); // STAGE 7
                    var newSchedule = ComputeScheduleStatusAt(o, newClock); // STAGE 7

                    if (oldSchedule != newSchedule)
                    {
                        changedOrders.Add(o.Id); // STAGE 7
                    }
                }
            }

            foreach (int id in changedOrders)
                Observers.NotifyItemUpdated(id); // STAGE 7

            if (changedOrders.Count > 0)
                Observers.NotifyListUpdated(); // STAGE 7
        }

        private static BO.ScheduleStatus ComputeScheduleStatusAt(DO.Order order, DateTime clock)
        {
            var cfg = AdminManager.GetConfig();
            var diff = clock - order.CreatedAt;

            if (diff <= cfg.RiskTime) return BO.ScheduleStatus.OnTime;
            if (diff <= cfg.MaxDeliveryTime) return BO.ScheduleStatus.InRisk;
            return BO.ScheduleStatus.Late;
        }

        internal static async Task SimulateOrdersAsync()
        {
            if (s_simulationMutex.CheckAndSetInProgress())
                return;

            try
            {
                DateTime now = AdminManager.Now;

                
                var changedOrderIds = new HashSet<int>();
                var changedCourierIds = new HashSet<int>();
                bool listChanged = false;

                lock (AdminManager.BlMutex)
                {
                    var cfg = AdminManager.GetConfig();
                    var couriers = _dal.Courier.ReadAll().Where(c => c.Active).ToList();
                    var orders = _dal.Order.ReadAll().ToList();
                    var deliveries = _dal.Delivery.ReadAll().ToList();

                    
                    var activeDeliveryByCourier =
                        deliveries.Where(d => d.EndDelivery == null)
                                  .GroupBy(d => d.CourierId)
                                  .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.StartDelivery).First());

                    var orderHasActiveDelivery = deliveries.Any()
                        ? deliveries.Where(d => d.EndDelivery == null)
                                    .Select(d => d.OrderId)
                                    .ToHashSet()
                        : new HashSet<int>();

                    foreach (var courier in couriers)
                    {
                        bool hasActive = activeDeliveryByCourier.TryGetValue(courier.Id, out var activeDel);

                        if (!hasActive)
                        {
                            
                            if (!Chance(20))
                                continue;

                            var openOrders = orders
                                .Where(o => ComputeOrderStatus(o) == BO.OrderStatus.Open &&
                                            !orderHasActiveDelivery.Contains(o.Id))
                                .ToList();

                            if (openOrders.Count == 0)
                                continue;

                            double courierMax = courier.MaximumPersonalDistanceForDelivery.HasValue
                                ? (double)courier.MaximumPersonalDistanceForDelivery.Value
                                : (double)cfg.MaxRange;

                            double maxDistance = Math.Min(courierMax, (double)cfg.MaxRange);

                            var candidates = new List<(DO.Order order, double airDistance)>();
                            foreach (var o in openOrders)
                            {
                                double air = ComputeAirDistance(o);
                                if (air <= maxDistance)
                                    candidates.Add((o, air));
                            }

                            if (candidates.Count == 0)
                                continue;

                            var chosen = candidates[s_rand.Next(candidates.Count)];
                            var chosenOrder = chosen.order;
                            var chosenDistance = chosen.airDistance;

                            
                            int newDeliveryId = _dal.Delivery.Create(new DO.Delivery
                            {
                                OrderId = chosenOrder.Id,
                                CourierId = courier.Id,
                                ShippingType = courier.ShippingType,
                                StartDelivery = now,
                                Distance = chosenDistance,
                                EndDelivery = null,
                                CompletionType = null
                            });

                           
                            orderHasActiveDelivery.Add(chosenOrder.Id);
                            activeDeliveryByCourier[courier.Id] = _dal.Delivery.Read(newDeliveryId)!;

                            
                            changedOrderIds.Add(chosenOrder.Id);
                            changedCourierIds.Add(courier.Id);
                            listChanged = true;
                        }
                        else
                        {
                            
                            if (Chance(10))
                            {
                                _dal.Delivery.Update(activeDel with
                                {
                                    EndDelivery = now,
                                    CompletionType = DO.DeliveryCompletionType.Cancelled
                                });

                                changedOrderIds.Add(activeDel.OrderId);
                                changedCourierIds.Add(courier.Id);
                                listChanged = true;

                                continue;
                            }

                            var order = orders.FirstOrDefault(o => o.Id == activeDel.OrderId);
                            if (order is null)
                                continue;

                            double distanceKm = activeDel.Distance;
                            if (distanceKm <= 0)
                                distanceKm = ComputeAirDistance(order);

                            double speed = GetCourierSpeedKmPerHour(courier, cfg);
                            double required = CalcRequiredMinutes(distanceKm, speed) + RandomBufferMinutes();

                            
                            if ((now - activeDel.StartDelivery) >= TimeSpan.FromMinutes(required))
                            {
                                _dal.Delivery.Update(activeDel with
                                {
                                    EndDelivery = now,
                                    CompletionType = DO.DeliveryCompletionType.Provided
                                });

                                changedOrderIds.Add(activeDel.OrderId);
                                changedCourierIds.Add(courier.Id);
                                listChanged = true;
                            }
                        }
                    }
                } 

       
                foreach (int orderId in changedOrderIds)
                    Observers.NotifyItemUpdated(orderId);

                
                foreach (int courierId in changedCourierIds)
                    CourierManager.Observers.NotifyItemUpdated(courierId);

               
                if (listChanged)
                {
                    Observers.NotifyListUpdated();
                    CourierManager.Observers.NotifyListUpdated();
                }

                await Task.CompletedTask;
            }
            finally
            {
                s_simulationMutex.UnsetInProgress();
            }
        }
    }
}