namespace Dal;
using DalApi;
public class DalList : IDal
{
    public ICourier Courier { get; } = new CourierImplementation();
    public  IDelivery Delivery { get; } = new DeliveryImplementation();
    public IOrder Order { get; } = new OrderImplementation();
    public IConfig Config { get; } = new ConfigImplementation();


    public void ResetDB()
    {
        Courier.DeleteAll();
        Delivery.DeleteAll();
        Order.DeleteAll();
        Config.Reset();
    }
}
