using BlApi;
using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlImplementation;

internal class Bl : IBl
{
    public ICourier courier { get; } = new CourierImplementation();
    public IOrder order { get; } = new OrderImplementation();
    public IDelivery delivery { get; } = new DeliveryImplementation();
}


