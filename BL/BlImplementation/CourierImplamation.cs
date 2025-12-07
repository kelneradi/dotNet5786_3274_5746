using Helpers;
using static BO.Exeception;
{
    
}

public class CourierService : ICourier
{
    /// <summary>
    /// A helper function to login a courier or admin/manager
    /// </summary>
    /// <param name="id"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    /// <exception cref="BO.Exeception.InvalidInputException"></exception>
    public UserRole Login(string id, string password)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(password))
            throw new BO.Exeception.InvalidInputException("Format ERROR");

        return CourierManager.Login(id, password);
    }
    /// <summary>
    /// returns a list of couriers according to the given filters and sorting
    /// </summary>
    /// <param name="requesterId"></param>
    /// <param name="isActiveFilter"></param>
    /// <param name="sortBy"></param>
    /// <returns></returns>
    public IEnumerable<BO.CourierInList> GetCourierList(
        string requesterId,
        bool? isActiveFilter,
        CourierListSortBy? sortBy)
    {
        ValidateRequester(requesterId, mustBeAdmin: true);

        var list = CourierManager.GetAllCouriers();

        if (isActiveFilter != null)
            list = list.Where(c => c.Active == isActiveFilter.Value);

        list = sortBy switch
        {
            null => list.OrderBy(c => c.Id),
            CourierListSortBy.ByName => list.OrderBy(c => c.FullName),
            CourierListSortBy.ByActive => list.OrderBy(c => c.Active),
            _ => list.OrderBy(c => c.Id)
        };

        return list;
    }
    /// <summary>
    /// gives detailed information about a specific courier
    /// </summary>
    /// <param name="requesterId"></param>
    /// <param name="courierId"></param>
    /// <returns></returns>
    public BO.Courier GetCourierDetails(string requesterId, string courierId)
    {
        ValidateRequester(requesterId, mustBeAdmin: true);
        ValidateId(courierId);

        return CourierManager.GetCourier(courierId);
    }
    /// <summary>
    /// updates the information of a specific courier
    /// </summary>
    /// <param name="requesterId"></param>
    /// <param name="courier"></param>
    public void UpdateCourier(string requesterId, BO.Courier courier)
    {
        ValidateRequester(requesterId, mustBeAdmin: true);
        ValidateCourierFormat(courier);

        CourierManager.UpdateCourier(courier);
    }
    /// <summary>
    /// deletes a specific courier from the system
    /// </summary>
    /// <param name="requesterId"></param>
    /// <param name="courierId"></param>
    public void DeleteCourier(string requesterId, string courierId)
    {
        ValidateRequester(requesterId, mustBeAdmin: true);
        ValidateId(courierId);

        CourierManager.DeleteCourier(courierId);
    }
    /// <summary>
    /// add a new courier to the system
    /// </summary>
    /// <param name="requesterId"></param>
    /// <param name="courier"></param>
    public void AddCourier(string requesterId, BO.Courier courier)
    {
        ValidateRequester(requesterId, mustBeAdmin: true);
        ValidateCourierFormat(courier);

        CourierManager.AddCourier(courier);
    }
    /// <summary>
    /// checks if the requester is valid and has the required permissions
    /// </summary>
    /// <param name="requesterId"></param>
    /// <param name="mustBeAdmin"></param>
    /// <exception cref="BO.Exeception.InvalidInputException"></exception>
   
    /// <summary>
    /// checks if the given id is in a valid format
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    
    /// <summary>
    /// checks if all the fields of the courier are in a valid format
    /// </summary>
    /// <param name="c"></param>
    /// <exception cref="BO.Exeception.InvalidInputException"></exception>
    private void ValidateCourierFormat(BO.Courier c)
    {
        if (!IsIsraeliValidId(c.Id))
            throw new BO.Exeception.InvalidInputException("Courier id is not valid");

        if (!PhoneValid(c.Phone))
            throw new BO.Exeception.InvalidInputException(" Invalid phone number");

        if (!IsValidEmail(c))
            throw new BO.Exeception.InvalidInputException ("Invalid Email");
    }

    

   
}