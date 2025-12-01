using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;

namespace Helpers;

internal static class OrderManager
{
    private static IDal s_dal = Factory.Get;
    internal static BO.Order ToBO(DO.Order orderDO)
    {
        return new BO.Order
        {
            Id = orderDO.Id,
            Type = orderDO.Type is null
                ? throw new BO.BoException("Order type is missing in DO.Order.")
                : (BO.OrderType)orderDO.Type,
            Description = orderDO.Description,
            Address = orderDO.Address,
            Latitude = orderDO.Latitude,
            Longitude = orderDO.Longitude,
            CustomerName = orderDO.CustomerName,
            CustomerPhone = orderDO.CustomerPhone,
            Volume = orderDO.Volume,
            Weight = orderDO.Weight,
            IsHot = orderDO.IsHot,
            CreatedAt = orderDO.CreatedAt
        };
    }

    internal static IEnumerable<BO.Order> GetAllOrders()
    {
        try
        {
            return s_dal.Order
                        .ReadAll()
                        .Select(o => ToBO(o));
        }
        catch (Exception ex)
        {
            throw new BO.BoException("Failed to get all orders from DAL.", ex);
        }
    }
}
