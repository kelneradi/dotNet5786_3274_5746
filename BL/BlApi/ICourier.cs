public interface ICourier
{
    UserRole Login(string id, string password);

    IEnumerable<BO.CourierInList> GetCourierList(
        string requesterId,
        bool? isActiveFilter = null,
        CourierListSortBy? sortBy = null);

    BO.Courier GetCourierDetails(string requesterId, string courierId);

    void UpdateCourier(string requesterId, BO.Courier courier);

    void DeleteCourier(string requesterId, string courierId);

    void AddCourier(string requesterId, BO.Courier courier);
}
