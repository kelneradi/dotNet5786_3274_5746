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
    internal static DO.Order ToDO(BO.Order orderBO)
    {
        return new DO.Order
        {
            Id = orderBO.Id,
            Type = (DO.OrderType)orderBO.Type,
            Description = orderBO.Description,
            Address = orderBO.Address,
            Latitude = orderBO.Latitude,
            Longitude = orderBO.Longitude,
            CustomerName = orderBO.CustomerName,
            CustomerPhone = orderBO.CustomerPhone,
            Volume = orderBO.Volume,
            Weight = orderBO.Weight,
            IsHot = orderBO.IsHot,
            CreatedAt = orderBO.CreatedAt
        };
    }

    internal static DO.Order ToDO(BO.Order orderBO)
    {
        return new DO.Order
        {
            Id = orderBO.Id,
            Type = (DO.OrderType)orderBO.Type,
            Description = orderBO.Description,
            Address = orderBO.Address,
            Latitude = orderBO.Latitude,
            Longitude = orderBO.Longitude,
            CustomerName = orderBO.CustomerName,
            CustomerPhone = orderBO.CustomerPhone,
            Volume = orderBO.Volume,
            Weight = orderBO.Weight,
            IsHot = orderBO.IsHot,
            CreatedAt = orderBO.CreatedAt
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
    internal static IEnumerable<BO.Order> GetOrdersByType(BO.OrderType type)
    {
        try
        {
            return s_dal.Order
                        .ReadAll(o => o.Type == (DO.OrderType)type)
                        .Select(o => ToBO(o));
        }
        catch (Exception ex)
        {
            throw new BO.BoException($"Failed to get orders of type {type} from DAL.", ex);
        }
    }
}


