using BL.Helpers;
using BlApi;
using BO;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

public class CourierImplementation : ICourier
{
    public UserRole Login(int id, string password)
    {
        return CourierManager.Login(id, password);
    }

    public Courier GetCourierDetails(int requesterId, int courierId)
    {
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);

        if (!CourierManager.IsIsraeliValidId(courierId))
            throw new BLUnauthorizedException("Invalid courier id");

        return CourierManager.GetCourier(courierId);
    }

    public Courier? Read(int requesterId, int id)
    {
        
        return CourierManager.GetCourier(id);
    }

    public IEnumerable<CourierInList> ReadAll(int requesterId)
    {
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);

        return CourierManager.GetAllCouriers();
    }

    public IEnumerable<CourierInList> GetCourierList(
        int requesterId,
        bool? isActiveFilter = null,
        CourierListSortBy sortBy = CourierListSortBy.ById)
    {
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);

        var list = CourierManager.GetAllCouriers();

        if (isActiveFilter.HasValue)
            list = list.Where(c => c.Active == isActiveFilter.Value);

        return sortBy switch
        {
            CourierListSortBy.ByName   => list.OrderBy(c => c.FullName),
            CourierListSortBy.ByActive => list.OrderBy(c => c.Active),
            _                          => list.OrderBy(c => c.Id),
        };
    }

    public async Task UpdateCourier(int requesterId, Courier courier)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);
        CourierManager.ValidateCourierFormat(courier);
        await CourierManager.UpdateCourierAsync(courier);
    }

    public void DeleteCourier(int requesterId, int courierId)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);
        CourierManager.DeleteCourier(courierId);
    }

    public async Task AddCourier(int requesterId, Courier courier)
    {
        AdminManager.ThrowOnSimulatorIsRunning(); // STAGE 7
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);
        CourierManager.ValidateCourierFormat(courier);
        await CourierManager.AddCourierAsync(courier);
    }

    #region Stage 5 - Observer

    public void AddObserver(Action listObserver) =>
        CourierManager.Observers.AddListObserver(listObserver);//stage 5


    public void AddObserver(int id, Action observer) =>
        CourierManager.Observers.AddObserver(id, observer);//stage 5


    public void RemoveObserver(Action listObserver) =>
        CourierManager.Observers.RemoveListObserver(listObserver);//stage 5


    public void RemoveObserver(int id, Action observer) =>
        CourierManager.Observers.RemoveObserver(id, observer);//stage 5


    #endregion
}
