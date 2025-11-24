namespace Dal;
using System;
using DalApi;
sealed internal class DalList : IDal
{
    public static IDal Instance { get; } = new DalList();
    private DalList() { }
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
