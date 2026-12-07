using BL.Helpers;
using BlApi;
using BO;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class CourierImplementation : ICourier
{
    private static readonly IBl s_bl = Factory.Get();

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
            CourierListSortBy.ByName => list.OrderBy(c => c.FullName),
            CourierListSortBy.ByActive => list.OrderBy(c => c.Active),
            _ => list.OrderBy(c => c.Id),
        };
    }

    

    public async Task UpdateCourierAsync(int requesterId, Courier courier)
    {
        //we do not want an action to be made while the simulator is running
        AdminManager.ThrowOnSimulatorIsRunning();

        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);
        CourierManager.ValidateCourierFormat(courier);

        // we use await to make sure that action was finished 
        await CourierManager.UpdateCourierAsync(requesterId, courier);
    }
    public double CalculateSalary(int courierId)
    {
        return CourierManager.CalculateSalary(courierId);
    }

    public async Task AddCourierAsync(int requesterId, Courier courier)
    {
        
        AdminManager.ThrowOnSimulatorIsRunning();

        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);
        CourierManager.ValidateCourierFormat(courier);

        
        await CourierManager.AddCourierAsync(courier);
    }

    public void DeleteCourier(int requesterId, int courierId)
    {
        
        AdminManager.ThrowOnSimulatorIsRunning();

        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);
        CourierManager.DeleteCourier(courierId);
    }

    #region Stage 5 - Observer

    public void AddObserver(Action listObserver) =>
        CourierManager.Observers.AddListObserver(listObserver);

    public void AddObserver(int id, Action observer) =>
        CourierManager.Observers.AddObserver(id, observer);

    public void RemoveObserver(Action listObserver) =>
        CourierManager.Observers.RemoveListObserver(listObserver);

    public void RemoveObserver(int id, Action observer) =>
        CourierManager.Observers.RemoveObserver(id, observer);

    #endregion
}