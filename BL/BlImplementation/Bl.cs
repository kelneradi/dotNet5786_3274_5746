using BlApi;

namespace BlImplementation;

internal class Bl : IBl
{
    public ICourier Couriers { get; } = new CourierImplementation();
    public IOrder Orders { get; } = new OrderImplementation();
    public IAdmin Admin { get; } = new AdminImplementation();
}

