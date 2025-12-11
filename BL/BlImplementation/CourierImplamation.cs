using Helpers;
using BO;
using System.Collections.Generic;
using System.Linq;

public class CourierImplementation : ICourier
{

    public Courier GetCourierDetails(string requesterId, string courierId)
    {
        CourierManager.ValidateRequester(requesterId, true);

        if (!CourierManager.IsIsraeliValidId(courierId))
            throw new BO.Exception.InvalidInputException("Invalid courier id");

        return CourierManager.GetCourier(courierId);
    }

    public void UpdateCourier(string requesterId, Courier courier)
    {
        CourierManager.ValidateRequester(requesterId, true);
        CourierManager.ValidateCourierFormat(courier);
        CourierManager.UpdateCourier(courier);
    }

    public void DeleteCourier(string requesterId, string courierId)
    {
        CourierManager.ValidateRequester(requesterId, true);

        if (!CourierManager.IsIsraeliValidId(courierId))
            throw new BO.Exception.InvalidInputException("Invalid courier id");

        CourierManager.DeleteCourier(courierId);
    }

    public void AddCourier(string requesterId, Courier courier)
    {
        CourierManager.ValidateRequester(requesterId, true);
        CourierManager.ValidateCourierFormat(courier);
        CourierManager.AddCourier(courier);
    }
    public BO.UserRole Login(string id, string password)
    {
        return CourierManager.Login(id, password);
    }

    public IEnumerable<CourierInList> GetCourierList(string requesterId, bool? isActiveFilter = null, CourierListSortBy? sortBy = null)
    {
        CourierManager.ValidateRequester(requesterId, true);

        var list = CourierManager.GetAllCouriers();

        if (isActiveFilter.HasValue)
            list = list.Where(c => c.Active == isActiveFilter.Value);

        return sortBy switch
        {
            BO.CourierListSortBy.ByName => list.OrderBy(c => c.FullName),
            BO.CourierListSortBy.ByActive => list.OrderBy(c => c.Active),
            _ => list.OrderBy(c => c.Id)
        };
    }
    public Courier Read(string id) => CourierManager.GetCourier(id);
    public IEnumerable<CourierInList> ReadAll(Func<CourierInList, bool>? filter = null)
    {
        var list = CourierManager.GetAllCouriers();

        if (filter != null)
            list = list.Where(filter);

        return list;
    }

}


