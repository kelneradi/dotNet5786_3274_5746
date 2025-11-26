using DalApi;
using DO;
namespace Dal;

internal class DeliveryImplementation : IDelivery
{
    public void Create(Delivery item)
    {
        List<Delivery> Couriers = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        if (Couriers.Exists(it => it.Id == item.Id))
            throw new DalAlreadyExistsException($"Delivery with ID={item.Id} already exists");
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
        return Deliveries.Find(it => it.Id == id);
    }

    public Delivery? Read(Predicate<Delivery> filter)
    {
        List<Delivery> Couriers = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        return Couriers.Find(filter);
    }

    public Delivery? Read(Func<Delivery, bool> filter)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Delivery> ReadAll(Predicate<Delivery>? filter)
    {
        List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        return filter == null ? Deliveries : Deliveries.FindAll(filter);
    }

    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? filter = null)
    {
        throw new NotImplementedException();
    }

    public void Update(Delivery item)
    {
        List<Delivery> Deliveries = XMLTools.LoadListFromXMLSerializer<Delivery>(Config.s_deliveries_xml);
        if (Deliveries.RemoveAll(it => it.Id == item.Id) == 0)
            throw new DalDoesNotExistException($"Delivery with ID={item.Id} does Not exist");
        Deliveries.Add(item);
        XMLTools.SaveListToXMLSerializer(Deliveries, Config.s_orders_xml);
    }

}

