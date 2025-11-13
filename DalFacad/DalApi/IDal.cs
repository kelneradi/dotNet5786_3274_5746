using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DalApi
{
    public interface IDal
    {
        ICourier Courier { get; }
        IDelivery Delivery { get; }
        IOrder Order { get; }
        IConfig Config { get; }
        void ResetDB();


    }
}
