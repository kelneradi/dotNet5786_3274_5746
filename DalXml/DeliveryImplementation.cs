using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Dal;

internal class DeliveryImplementation : IDelivery
{
    
    public int Create(Delivery item)
    {
        List<Delivery> deliveries =
            XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);

        int newId = Config.NextDeliveryId;
        Delivery copy = item with { Id = newId };

        deliveries.Add(copy);

        XMLTools.SaveListToXMLSerializer(deliveries, Config.s_deliveries_xml);
        return newId;
    }
    
    public void Delete(int id)
    {
        List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        if (Deliveries.RemoveAll(it => it.Id == id) == 0)
            throw new DalDoesNotExistException($"Delivery with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(Deliveries, Config.s_deliveries_xml);
    }
    
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(new List<Delivery>(), Config.s_deliveries_xml);
    }

    
    public Delivery? Read(int id)
    {
        List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        return Deliveries.FirstOrDefault(d => d.Id == id);
    }
    
    public Delivery? Read(Func<Delivery, bool> filter)
    {
        List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        return Deliveries.FirstOrDefault(filter);
    }
    
    public IEnumerable<Delivery> ReadAll(Predicate<Delivery>? filter)
    {
        List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        return filter == null ? Deliveries : Deliveries.FindAll(filter);
    }
    
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? filter = null)
    {
        List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        return filter == null ? Deliveries : Deliveries.Where(filter);
    }
    
    public void Update(Delivery item)
    {
        List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        int index = Deliveries.FindIndex(d => d.Id == item.Id);
        if (index < 0)
            throw new DalDoesNotExistException($"Delivery with ID={item.Id} does Not exist");
        Deliveries[index] = item;
        XMLTools.SaveListToXMLSerializer(Deliveries, Config.s_deliveries_xml);
       
    }

}

