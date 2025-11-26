using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers;

    internal static class CourierManager
    {
        private static IDal s_dal = Factory.Get;
    };
    public static BO.Courier ToBO(this DO.Courier courierDO)
    {
      try 
            {
            if (courierDO == null)
            {
               return null;
            }
            return new BO.Courier()
            {
             Id = courierDO.Id,
             FullName = courierDO.FullName,
             Phone = courierDO.Phone,
             Mail = courierDO.Mail,
             Password = courierDO.Password,
             Active = courierDO.Active,
             ShippingType = (BO.ShippingType)courierDO.ShippingType,
             MaximumPersonalDistanceForDelivery = courierDO.MaximumPersonalDistanceForDelivery,
             StartWork = courierDO.StartWork

            };

      }
      catch (Exception ex)
      {
         throw new BO.CourierException($"Error converting DO.Courier to BO.Courier: {ex.Message}", ex);
      }
    }
