using System.Collections.Generic;
using BO;

namespace BlApi
{

    public interface IOrder : IObservable //stage 5 
    {
        int[] GetOrderSummary(int requesterId);

        IEnumerable<OrderInList> GetOrderList(
            int requesterId,
            OrderInListProperty? filterBy = null,
            object? filterValue = null,
            OrderInListProperty? sortBy = null);

        Order Read(int requesterId, int orderId);

        IEnumerable<OrderInList> ReadAll(int requesterId);

        Order GetOrder(int requesterId, int orderId);

        Task UpdateOrderAsync(int requesterId, Order order);
        void CancelOrder(int requesterId, int orderId);
        void DeleteOrder(int requesterId, int orderId);
        Task<int> AddOrderAsync(int requesterId, Order order);

        Task CompleteDeliveryAsync(int adminId, int courierId, int deliveryId);

        Task SelectOrderForDelivery(int requesterId, int courierId, int orderId);

        IEnumerable<ClosedDeliveryInList> GetClosedDeliveriesForCourier(
            int requesterId,
            int courierId,
            OrderType? orderTypeFilter = null,
            ClosedDeliverySortBy? sortBy = null);

        IEnumerable<OpenOrderInList> GetOpenOrdersForCourier(
            int requesterId,
            int courierId,
            OrderType? orderTypeFilter = null,
            OpenOrderSortBy? sortBy = null);
    }
}
