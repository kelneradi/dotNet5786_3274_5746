using System.Collections.Generic;
using BlApi;
using BO;
using BL.Helpers; 

namespace BlImplementation;
internal class OrderImplementation : IOrder
{
    public int[] GetOrderSummary(int requesterId) =>
        OrderManager.GetOrderSummary(requesterId);
    public Order Read(int requesterId, int orderId)
            => OrderManager.GetOrder(requesterId, orderId);

    public IEnumerable<OrderInList> ReadAll(int requesterId)
        => OrderManager.GetOrderList(requesterId, null, null, null);
    
    public IEnumerable<OrderInList> GetOrderList(
        int requesterId,
        OrderInListProperty? filterBy = null,
        object? filterValue = null,
        OrderInListProperty? sortBy = null) =>
        OrderManager.GetOrderList(requesterId, filterBy, filterValue, sortBy);

    public Order GetOrder(int requesterId, int orderId) =>
        OrderManager.GetOrder(requesterId, orderId);

    public void UpdateOrder(int requesterId, Order order) =>
        OrderManager.UpdateOrder(requesterId, order);

    public void CancelOrder(int requesterId, int orderId) =>
        OrderManager.CancelOrder(requesterId, orderId);

    public void DeleteOrder(int requesterId, int orderId) =>
        OrderManager.DeleteOrder(requesterId, orderId);

    public void AddOrder(int requesterId, Order order) =>
        OrderManager.AddOrder(requesterId, order);

    public void CompleteDelivery(int requesterId, int courierId, int deliveryId) =>
        OrderManager.CompleteDelivery(requesterId, courierId, deliveryId);

    public void SelectOrderForDelivery(int requesterId, int courierId, int orderId) =>
        OrderManager.SelectOrderForDelivery(requesterId, courierId, orderId);

    public IEnumerable<ClosedDeliveryInList> GetClosedDeliveriesForCourier(
        int requesterId,
        int courierId,
        OrderType? orderTypeFilter = null,
        ClosedDeliverySortBy? sortBy = null) =>
        OrderManager.GetClosedDeliveriesForCourier(requesterId, courierId, orderTypeFilter, sortBy);

    public IEnumerable<OpenOrderInList> GetOpenOrdersForCourier(
        int requesterId,
        int courierId,
        OrderType? orderTypeFilter = null,
        OpenOrderSortBy? sortBy = null) =>
        OrderManager.GetOpenOrdersForCourier(requesterId, courierId, orderTypeFilter, sortBy);

    #region Stage 5 - Observer

    public void AddObserver(Action listObserver) =>
        OrderManager.Observers.AddListObserver(listObserver);//stage 5


    public void AddObserver(int id, Action observer) =>
        OrderManager.Observers.AddObserver(id, observer);//stage 5


    public void RemoveObserver(Action listObserver) =>
        OrderManager.Observers.RemoveListObserver(listObserver);//stage 5


    public void RemoveObserver(int id, Action observer) =>
        OrderManager.Observers.RemoveObserver(id, observer);//stage 5


    #endregion

}
