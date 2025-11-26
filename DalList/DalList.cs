// DalList is implemented here using the Singleton pattern:
// - sealed internal = the class cannot be inherited and is only visible inside the Dal project.
// - The line 'public static IDal Instance { get; } = new DalList();'
//   creates a single static instance of DalList that is shared by the whole application.
//   In other words – there is exactly one DalList object that everyone uses.
// - The private constructor 'private DalList() { }' prevents creating new instances
//   (you cannot call 'new DalList()' from other files).
// - Through this single instance we access Student, Course, Link and Config,
//   and we can call ResetDB, which clears all the data and resets the running IDs.
namespace Dal;
using System;     
using DalApi;

public sealed class DalList : IDal
{
    private static readonly Lazy<IDal> s_instance =
        new Lazy<IDal>(() => new DalList(), true);

    public static IDal Instance => s_instance.Value;

    private DalList() { }

    public ICourier Courier { get; } = new CourierImplementation();
    public IDelivery Delivery { get; } = new DeliveryImplementation();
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
