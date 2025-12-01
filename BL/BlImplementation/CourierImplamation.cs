using BlApi;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlImplementation
{
    internal class CourierImplamation:ICourier
    {
        public string EnteringTheSystem(int ID, int password)
        {
            (ID != 0 ? CourierManager.Entering : throw BO.Exception("ID is null");

        }
    }
}
