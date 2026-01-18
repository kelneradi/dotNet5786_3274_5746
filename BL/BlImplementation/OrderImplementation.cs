using BL.Helpers; 
using BlApi;
using BO;
using Helpers;
using System.Collections.Generic;

namespace BlImplementation;
internal class OrderImplementation : IOrder
{
    public int[] GetOrderSummary(int requesterId) =>
        OrderManager.GetOrderSummary(requesterId); // read-only

    public Order Read(int requesterId, int orderId) =>
        OrderManager.GetOrder(requesterId, orderId); // read-only 

    public IEnumerable<OrderInList> ReadAll(int requesterId) =>
        OrderManager.GetOrderList(requesterId, null, null, null); // read-only

    public async Task UpdateOrder(int requesterId, Order order)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        await OrderManager.UpdateOrderAsync(order);
    }


    public void CancelOrder(int requesterId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        OrderManager.CancelOrder(requesterId, orderId);
    }

    public void DeleteOrder(int requesterId, int orderId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        OrderManager.DeleteOrder(requesterId, orderId);
    }

    public async Task AddOrder(int requesterId, Order order)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        await OrderManager.AddOrderAsync(order);
    }


    public void CompleteDelivery(int requesterId, int courierId, int deliveryId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        OrderManager.CompleteDelivery(requesterId, courierId, deliveryId);
    }

    public async void SelectOrderForDelivery(int requesterId, int courierId, int orderId)
{
    AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
    await OrderManager.SelectOrderForDeliveryAsync(requesterId, courierId, orderId);
}

    public IEnumerable<OrderInList> GetOrderList(
        int requesterId,
        OrderInListProperty? filterBy = null,
        object? filterValue = null,
        OrderInListProperty? sortBy = null)
    {
        return OrderManager.GetOrderList(requesterId, filterBy, filterValue, sortBy);
    }


    public IEnumerable<ClosedDeliveryInList> GetClosedDeliveriesForCourier(
        int requesterId,
        int courierId,
        OrderType? orderTypeFilter = null,
        ClosedDeliverySortBy? sortBy = null) =>
        OrderManager.GetClosedDeliveriesForCourier(requesterId, courierId, orderTypeFilter, sortBy);

    public Order GetOrder(int requesterId, int orderId) =>
    OrderManager.GetOrder(requesterId, orderId);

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
