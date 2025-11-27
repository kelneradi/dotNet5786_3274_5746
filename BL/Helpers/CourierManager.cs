using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;

namespace Helpers;


internal static class CourierManager
{
  
 
    private static IDal s_dal = Factory.Get; // stage 4


    internal static BO.Courier ToBO(DO.Courier courierDO)
    {
        return new BO.Courier
        {
            Id = courierDO.Id,
            FullName = courierDO.FullName,
            Phone = courierDO.Phone,
            Mail = courierDO.Mail,
            // Keep this line only if BO.Courier actually has a Password property:
            Password = courierDO.Password,
            Active = courierDO.Active,
            ShippingType = (BO.ShippingType)courierDO.ShippingType,
            MaximumPersonalDistanceForDelivery = courierDO.MaximumPersonalDistanceForDelivery,
            StartWork = courierDO.StartWork
        };
    }

 
    internal static IEnumerable<BO.Courier> GetAllCouriers()
    {
        try
        {
            // Read all couriers from DAL (DO layer) and map each one to BO.Courier
            return s_dal.Courier
                        .ReadAll()               // IEnumerable<DO.Courier>
                        .Select(c => ToBO(c));   // LINQ + lambda + mapping to BO
        }
        catch (Exception ex)
        {
            
            throw new BO.BoException("Failed to get all couriers from DAL.", ex);
        }
    }

    internal static IEnumerable<BO.Courier> GetActiveCouriers()
    {
        try
        {
            return s_dal.Courier
                        .ReadAll(c => c.Active)  // filter in DAL: only active couriers
                        .Select(c => ToBO(c));   // convert DO -> BO
        }
        catch (Exception ex)
        {
            throw new BO.BoException("Failed to get active couriers from DAL.", ex);
        }
    }
}
