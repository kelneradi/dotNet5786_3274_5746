namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Linq;

internal class OrderImplementation : IOrder
{
    public void Create(Order item)
    {
        List<Order> orders =
            XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);

        int newId = Config.NextOrderId;
        Order copy = item with { Id = newId };

        orders.Add(copy);

        XMLTools.SaveListToXMLSerializer(orders, Config.s_orders_xml);
    }

    public Order? Read(int id)
    {
        List<Order> orders =
            XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);

        return orders.FirstOrDefault(o => o.Id == id);
    }

    public Order? Read(Func<Order, bool> filter)
    {
        List<Order> orders =
            XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);

        return orders.FirstOrDefault(filter);
    }

    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null)
    {
        List<Order> orders =
            XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);

        return filter == null ? orders : orders.Where(filter);
    }

    public void Update(Order item)
    {
        List<Order> orders =
            XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);

        int index = orders.FindIndex(o => o.Id == item.Id);
        if (index < 0)
            throw new DalDoesNotExistException($"Order with ID={item.Id} does Not exist");

        orders[index] = item;

        XMLTools.SaveListToXMLSerializer(orders, Config.s_orders_xml);
    }

    public void Delete(int id)
    {
        List<Order> orders =
            XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);

        if (orders.RemoveAll(o => o.Id == id) == 0)
            throw new DalDoesNotExistException($"Order with ID={id} does Not exist");

        XMLTools.SaveListToXMLSerializer(orders, Config.s_orders_xml);
    }

    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(
            new List<Order>(), Config.s_orders_xml);
    }
}
