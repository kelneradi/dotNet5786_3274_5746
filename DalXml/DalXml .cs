using DalApi;

namespace Dal;

// stage 3
sealed public class DalXml : IDal
{
    public IConfig Config { get; } = new ConfigImplementation();

    public ICourier Courier => throw new NotImplementedException();

    public IDelivery Delivery => throw new NotImplementedException();

    public IOrder Order => throw new NotImplementedException();

    public void ResetDB()
    {
        Courier.DeleteAll();
        Delivery.DeleteAll();
        Order.DeleteAll();
        Config.Reset();

    }
}