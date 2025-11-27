using BO;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Helpers;

internal static class CourierManager
{
    private static IDal s_dal = Factory.Get;
    public static BO.Courier ToBO(this DO.Courier courierDO)
    {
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

    internal static DO.Courier ToDO(this BO.Courier courierBO)
    {
        return new DO.Courier()
        {
            Id = courierBO.Id,
            FullName = courierBO.FullName,
            Phone = courierBO.Phone,
            Mail = courierBO.Mail,
            Password = courierBO.Password,
            Active = courierBO.Active,
            ShippingType = (DO.ShippingType)courierBO.ShippingType,
            MaximumPersonalDistanceForDelivery = courierBO.MaximumPersonalDistanceForDelivery,
            StartWork = courierBO.StartWork
        };
    }
    internal static IEnumerable<BO.Courier> GetAllCouriers()
    {
        try
        {
            
            return s_dal.Courier
                        .ReadAll()              
                        .Select(c => ToBO(c)); 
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
                        .ReadAll(c => c.Active)  
                        .Select(c => ToBO(c));   
        }
        catch (Exception ex)
        {
            throw new BO.BoException("Failed to get active couriers from DAL.", ex);
        }
    }


}










