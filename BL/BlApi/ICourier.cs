using System.Collections.Generic;
using System.Threading.Tasks;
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

        Task UpdateCourierAsync(int requesterId, Courier courier);//stage 7

        void DeleteCourier(int requesterId, int courierId);

        Task AddCourierAsync(int requesterId, Courier courier);//stage 7
        double CalculateSalary(int courierId); //Aditional method to calculate courier salary
    }
}
