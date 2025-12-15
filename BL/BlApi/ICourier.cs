using System.Collections.Generic;
using BO;

namespace BlApi
{
    public interface ICourier : IObservable //stage 5 
    {
        // Login by int ID
        UserRole Login(int id, string password);

        // Basic CRUD-style API
        Courier GetCourierDetails(int requesterId, int courierId);

        Courier? Read(int requesterId, int id);

        IEnumerable<CourierInList> ReadAll(int requesterId);

        IEnumerable<CourierInList> GetCourierList(
            int requesterId,
            bool? isActiveFilter = null,
            CourierListSortBy sortBy = CourierListSortBy.ById);

        void UpdateCourier(int requesterId, Courier courier);

        void DeleteCourier(int requesterId, int courierId);

        void AddCourier(int requesterId, Courier courier);
    }
}
