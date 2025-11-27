using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;

namespace Helpers;

internal static class DeliveryManager
{
    private static IDal s_dal = Factory.Get;

    internal static BO.Delivery ToBO(DO.Delivery deliveryDO)
    {
        return new BO.Delivery
        {
            Id = deliveryDO.Id,
            OrderId = deliveryDO.OrderId,
            CourierId = deliveryDO.CourierId,
            ShippingType = (BO.ShippingType)deliveryDO.ShippingType,
            StartDelivery = deliveryDO.StartDelivery,
            CurrentDistance = deliveryDO.CurrentDistance,
            CompletionType = (BO.DeliveryCompletionType?)deliveryDO.CompletionType,
            EndDelivery = deliveryDO.EndDelivery
        };
    }

    internal static IEnumerable<BO.Delivery> GetAllDeliveries()
    {
        try
        {
            return s_dal.Delivery
                        .ReadAll()
                        .Select(d => ToBO(d));
        }
        catch (Exception ex)
        {
            throw new BO.BoException("Failed to get all deliveries from DAL.", ex);
        }
    }
}
