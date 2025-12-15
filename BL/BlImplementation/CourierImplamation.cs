using System;
using System.Collections.Generic;
using System.Linq;
using BlApi;
using BO;
using Helpers;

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

    public void UpdateCourier(int requesterId, Courier courier)
    {
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);
        CourierManager.ValidateCourierFormat(courier);
        CourierManager.UpdateCourier(courier);
    }

    public void DeleteCourier(int requesterId, int courierId)
    {
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);

        if (!CourierManager.IsIsraeliValidId(courierId))
            throw new BLUnauthorizedException("Invalid courier id");

        CourierManager.DeleteCourier(courierId);
    }

    public void AddCourier(int requesterId, Courier courier)
    {
        CourierManager.ValidateRequester(requesterId, mustBeAdmin: true);
        CourierManager.ValidateCourierFormat(courier);
        CourierManager.AddCourier(courier);
    }
}
