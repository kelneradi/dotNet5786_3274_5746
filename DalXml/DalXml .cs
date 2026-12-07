using System;     
using DalApi;
using System.Diagnostics;

namespace Dal;

// stage 4 - Singleton
public sealed class DalXml : IDal
{
    private static readonly Lazy<IDal> s_instance =
        new Lazy<IDal>(() => new DalXml(), true);

    public static IDal Instance => s_instance.Value;

    private DalXml() { }
    

    public IConfig Config { get; } = new ConfigImplementation();
    public ICourier Courier { get; } = new CourierImplementation();
    public IDelivery Delivery { get; } = new DeliveryImplementation();
    public IOrder Order { get; } = new OrderImplementation();

    public void ResetDB()
    {
        Courier.DeleteAll();
        Delivery.DeleteAll();
        Order.DeleteAll();
        Config.Reset();
    }
}
