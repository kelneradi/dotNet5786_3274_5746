using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using BO;
using DO;

namespace BL.Helpers;

/// <summary>
/// Internal BL logic for Orders (IOrder).
/// Works with DAL and DO and returns only BO.
/// </summary>
internal static class OrderManager
{
    private static readonly IDal s_dal = DalApi.Factory.Get;

    internal static BO.Order ToBO(DO.Order orderDO)
    {
        if (orderDO is null)
            throw new Exception("Order DO is null");

        return new BO.Order
        {
            Id = orderDO.Id,
            Type = (BO.OrderType)orderDO.Type,
            Description = orderDO.Description,
            Address = orderDO.Address,
            Latitude = orderDO.Latitude,
            Longitude = orderDO.Longitude,
            CustomerName = orderDO.CustomerName,
            CustomerPhone = orderDO.CustomerPhone,
            Volume = orderDO.Volume,
            Weight = orderDO.Weight,
            IsHot = orderDO.IsHot,
            CreatedAt = orderDO.CreatedAt,
            OrderStatus = ComputeOrderStatus(orderDO),
            ScheduleStatus = ComputeScheduleStatus(orderDO)
        };
    }
    internal static DO.Order ToDO(BO.Order orderBO)
    {
        return new DO.Order
        {
            Id = orderBO.Id,
            Type = (DO.OrderType)orderBO.Type,
            Description = orderBO.Description,
            Address = orderBO.Address,
            Latitude = orderBO.Latitude,
            Longitude = orderBO.Longitude,
            CustomerName = orderBO.CustomerName,
            CustomerPhone = orderBO.CustomerPhone,
            Volume = orderBO.Volume,
            Weight = orderBO.Weight,
            IsHot = orderBO.IsHot,
            CreatedAt = orderBO.CreatedAt
        };
    }

    internal static DO.Order ToDO(BO.Order orderBO)
    {
        if (orderBO is null)
            throw new Exception("Order BO is null");

        return new DO.Order
        {
            Id = orderBO.Id,
            Type = (DO.OrderType)orderBO.Type,
            Description = orderBO.Description,
            Address = orderBO.Address,
            Latitude = orderBO.Latitude,
            Longitude = orderBO.Longitude,
            CustomerName = orderBO.CustomerName,
            CustomerPhone = orderBO.CustomerPhone,
            Volume = orderBO.Volume,
            Weight = orderBO.Weight,
            IsHot = orderBO.IsHot,
            CreatedAt = orderBO.CreatedAt
        };
    }


    private static void ValidateRequester(int requesterId)
    {
        if (requesterId <= 0)
            throw new Exception("Requester ID is invalid");
    }

    private static void ValidateOrder(BO.Order order)
    {
        if (string.IsNullOrWhiteSpace(order.CustomerName))
            throw new Exception("Customer name is required");

        if (string.IsNullOrWhiteSpace(order.Address))
            throw new Exception("Address is required");

        if (order.Weight < 0 || order.Volume < 0)
            throw new Exception("Invalid weight/volume");
    }

    private static OrderStatus ComputeOrderStatus(DO.Order orderDO)
    {
        // Simple demo – you can later use deliveries to decide Closed/InProgress
        // For now: all are Open.
        return OrderStatus.Open;
    }

    private static ScheduleStatus ComputeScheduleStatus(DO.Order orderDO)
    {
        var span = DateTime.Now - orderDO.CreatedAt;

        if (span.TotalHours < 1)
            return ScheduleStatus.OnTime;
        if (span.TotalHours < 3)
            return ScheduleStatus.AtRisk;
        return ScheduleStatus.Delayed;
    }


    internal static int[] GetOrderSummary(int requesterId)
    {
        ValidateRequester(requesterId);

        var allOrders = s_dal.Order.ReadAll().ToList();

        var statusValues = Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>().ToList();
        var scheduleValues = Enum.GetValues(typeof(ScheduleStatus)).Cast<ScheduleStatus>().ToList();

        int statusCount = statusValues.Count;
        int scheduleCount = scheduleValues.Count;

        int[] result = new int[statusCount * scheduleCount];

        // Required: GroupBy / group by LINQ
        var grouped = allOrders
            .Select(o => new
            {
                Status = ComputeOrderStatus(o),
                Schedule = ComputeScheduleStatus(o)
            })
            .GroupBy(x => new { x.Status, x.Schedule });

        foreach (var g in grouped)
        {
            int sIndex = statusValues.IndexOf(g.Key.Status);
            int scIndex = scheduleValues.IndexOf(g.Key.Schedule);
            if (sIndex < 0 || scIndex < 0)
                continue;

            int index = sIndex * scheduleCount + scIndex;
            result[index] = g.Count();
        }

        return result;
    }

    // GetOrderList

    internal static IEnumerable<OrderInList> GetOrderList(
        int requesterId,
        OrderInListProperty? filterBy,
        object? filterValue,
        OrderInListProperty? sortBy)
    {
        ValidateRequester(requesterId);

        var orders = s_dal.Order.ReadAll().ToList();
        var deliveries = s_dal.Delivery.ReadAll().ToList();

        // For each order – last delivery (if exists)
        var lastDeliveryByOrder = deliveries
            .GroupBy(d => d.OrderId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(d => d.StartDelivery).First());

        var list = orders.Select(o =>
        {
            var status = ComputeOrderStatus(o);
            var schedule = ComputeScheduleStatus(o);

            lastDeliveryByOrder.TryGetValue(o.Id, out var lastDelivery);

            return new OrderInList
            {
                DeliveryId = lastDelivery?.Id,
                OrderId = o.Id,
                Type = (BO.OrderType)o.Type!,
                AerialDistance = 0.0,                             
                OrderStatus = status,
                ScheduleStatus = schedule,
                TimeRemaining = TimeSpan.Zero,                   
                DeliveriesCount = deliveries.Count(d => d.OrderId == o.Id)
              // The rest fields (AerialDistance / TimeRemaining etc.)
             // can be filled later according to your BO definition.
            };
        });



        // Filtering
        if (filterBy != null && filterValue != null)
        {
            list = list.Where(o => MatchFilter(o, filterBy.Value, filterValue));
        }

        // Sorting
        if (sortBy == null)
        {
            // default sort by OrderStatus
            list = list.OrderBy(o => o.OrderStatus);
        }
        else
        {
            list = SortOrderInList(list, sortBy.Value);
        }

        return list.ToList();
    }

    private static bool MatchFilter(OrderInList o, OrderInListProperty property, object value)
    {
        return property switch
        {
            OrderInListProperty.OrderId =>
                value is int id && o.OrderId == id,

            OrderInListProperty.OrderType =>
                value is BO.OrderType t && o.Type == t,

            OrderInListProperty.OrderStatus =>
                value is OrderStatus s && o.OrderStatus == s,

            OrderInListProperty.ScheduleStatus =>
                value is ScheduleStatus ss && o.ScheduleStatus == ss,

            _ => true
        };
    }



    private static IEnumerable<OrderInList> SortOrderInList(
        IEnumerable<OrderInList> list,
        OrderInListProperty sortBy)
    {
        return sortBy switch
        {
            OrderInListProperty.OrderId => list.OrderBy(o => o.OrderId),
            OrderInListProperty.OrderType => list.OrderBy(o => o.Type),
            OrderInListProperty.OrderStatus => list.OrderBy(o => o.OrderStatus),
            OrderInListProperty.ScheduleStatus => list.OrderBy(o => o.ScheduleStatus),
            OrderInListProperty.AerialDistance => list.OrderBy(o => o.AerialDistance),
            OrderInListProperty.DeliveriesCount => list.OrderBy(o => o.DeliveriesCount),
            _ => list.OrderBy(o => o.OrderId)
        };
    }



    internal static BO.Order GetOrder(int requesterId, int orderId)
    {
        ValidateRequester(requesterId);

        var orderDO = s_dal.Order.Read(orderId)
            ?? throw new Exception($"Order {orderId} not found");

        return ToBO(orderDO);
    }

    internal static void AddOrder(int requesterId, BO.Order order)
    {
        ValidateRequester(requesterId);
        ValidateOrder(order);

        var doOrder = ToDO(order);
        s_dal.Order.Create(doOrder);
    }

    internal static void UpdateOrder(int requesterId, BO.Order order)
    {
        ValidateRequester(requesterId);
        ValidateOrder(order);

        var existing = s_dal.Order.Read(order.Id)
            ?? throw new Exception($"Order {order.Id} not found");

        order.CreatedAt = existing.CreatedAt;
        var updated = ToDO(order);
        s_dal.Order.Update(updated);
    }

    internal static void CancelOrder(int requesterId, int orderId)
    {
        ValidateRequester(requesterId);

        var orderDO = s_dal.Order.Read(orderId)
            ?? throw new Exception($"Order {orderId} not found");

        var status = ComputeOrderStatus(orderDO);
        if (status == OrderStatus.Closed)
            throw new Exception("Cannot cancel a closed order");

        // get all deliveries for this order
        var deliveries = s_dal.Delivery.ReadAll()
            .Where(d => d.OrderId == orderId)
            .OrderByDescending(d => d.StartDelivery)
            .ToList();

        var now = DateTime.Now;

        if (!deliveries.Any())
        {
            // Open order – create "fake" delivery
            var fakeDelivery = new DO.Delivery
            {
                OrderId = orderId,
                CourierId = 0,
                StartDelivery = now,
                EndDelivery = now,
                CompletionType = DO.DeliveryCompletionType.Cancelled
            };

            s_dal.Delivery.Create(fakeDelivery);
        }
        else
        {
            // In-progress order – update last delivery
            var last = deliveries.First();

            var updated = last with
            {
                EndDelivery = now,
                CompletionType = DO.DeliveryCompletionType.Cancelled
            };

            s_dal.Delivery.Update(updated);
        }
    }

    internal static void DeleteOrder(int requesterId, int orderId)
    {
        ValidateRequester(requesterId);

        // per spec: deleting orders is forbidden
        throw new Exception("Deleting orders is not allowed in this system.");
    }


    internal static void CompleteDelivery(int requesterId, int courierId, int deliveryId)
    {
        ValidateRequester(requesterId);

        var delivery = s_dal.Delivery.Read(deliveryId)
            ?? throw new Exception($"Delivery {deliveryId} not found");

        if (delivery.CourierId != courierId || requesterId != courierId)
            throw new Exception("Requester is not the courier of this delivery.");

        var updated = delivery with
        {
            EndDelivery = DateTime.Now,
            CompletionType = DO.DeliveryCompletionType.Provided
        };

        s_dal.Delivery.Update(updated);
    }

    internal static void SelectOrderForDelivery(int requesterId, int courierId, int orderId)
    {
        ValidateRequester(requesterId);

        if (requesterId != courierId)
            throw new Exception("Requester must be the same courier.");

        var orderDO = s_dal.Order.Read(orderId)
            ?? throw new Exception($"Order {orderId} not found");

        var status = ComputeOrderStatus(orderDO);
        if (status != OrderStatus.Open)
            throw new Exception("Order is not open for new delivery.");

        var existingActive = s_dal.Delivery.ReadAll()
            .Any(d => d.OrderId == orderId && d.EndDelivery == null);

        if (existingActive)
            throw new Exception("Order already has an active delivery.");

        var newDelivery = new DO.Delivery
        {
            OrderId = orderId,
            CourierId = courierId,
            StartDelivery = DateTime.Now,
            EndDelivery = null,
            CompletionType = null
        };

        s_dal.Delivery.Create(newDelivery);
    }

    internal static IEnumerable<ClosedDeliveryInList> GetClosedDeliveriesForCourier(
        int requesterId,
        int courierId,
        BO.OrderType? orderTypeFilter,
        ClosedDeliverySortBy? sortBy)
    {
        ValidateRequester(requesterId);

        var deliveries = s_dal.Delivery.ReadAll()
            .Where(d => d.CourierId == courierId && d.EndDelivery != null)
            .ToList();

        var orders = s_dal.Order.ReadAll().ToList();

        var query =
            from d in deliveries
            join o in orders on d.OrderId equals o.Id
            select new ClosedDeliveryInList
            {
                DeliveryId = d.Id,
                OrderId = o.Id,
                OrderType = (BO.OrderType)o.Type!,
                CompletionType = (BO.DeliveryCompletionType?)d.CompletionType ?? BO.DeliveryCompletionType.Provided,
                EndTime = d.EndDelivery!.Value,
                CustomerName = o.CustomerName
            };

        if (orderTypeFilter != null)
            query = query.Where(x => x.OrderType == orderTypeFilter);

        if (sortBy == null)
        {
            // default sort by completion type, then schedule status if you have it
            query = query.OrderBy(x => x.CompletionType);
        }
        else
        {
            query = sortBy switch
            {
                ClosedDeliverySortBy.OrderType => query.OrderBy(x => x.OrderType),
                ClosedDeliverySortBy.CompletionType => query.OrderBy(x => x.CompletionType),
                ClosedDeliverySortBy.EndTime => query.OrderBy(x => x.EndTime),
                _ => query.OrderBy(x => x.CompletionType)
            };
        }

        return query.ToList();
    }


    internal static IEnumerable<OpenOrderInList> GetOpenOrdersForCourier(
        int requesterId,
        int courierId,
        BO.OrderType? orderTypeFilter,
        OpenOrderSortBy? sortBy)
    {
        ValidateRequester(requesterId);

        var orders = s_dal.Order.ReadAll().ToList();
        var deliveries = s_dal.Delivery.ReadAll().ToList();

        // For simplicity: open = no delivery with EndTime == null
        var openOrders = orders
            .Where(o => !deliveries.Any(d => d.OrderId == o.Id && d.EndDelivery == null))
            .ToList();

        var query = openOrders.Select(o => new OpenOrderInList
        {
            Id = o.Id,
            Type = (BO.OrderType)o.Type!,
            CustomerName = o.CustomerName,
            // Aerial distance, schedule status etc. can be added later
        });

        if (orderTypeFilter != null)
            query = query.Where(x => x.Type == orderTypeFilter);

        if (sortBy == null)
        {
            // default sort by schedule status if you have it
            query = query.OrderBy(x => x.Id);
        }
        else
        {
            query = sortBy switch
            {
                OpenOrderSortBy.OrderId => query.OrderBy(x => x.Id),
                OpenOrderSortBy.OrderType => query.OrderBy(x => x.Type),
                _ => query.OrderBy(x => x.Id)
            };
        }

        return query.ToList();
    }
}
