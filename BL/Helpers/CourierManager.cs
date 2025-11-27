using DalApi;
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
        try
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
        catch (DO.CourierException ex)
        {
            throw new BO.CourierException(
                $"Error converting DO.Courier to BO.Courier: {ex.Message}", ex);
        }
    }
    public static DO.Courier ToDO(this BO.Courier courierBO)
    {
        try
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
        catch (BO.CourierException ex)
        {
            throw new DO.CourierException(
                $"Error converting BO.Courier to DO.Courier: {ex.Message}", ex);
        }
    }



}




    
