namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Linq;

internal class OrderImplementation : IOrder
{
    static Order getOrder(XElement s)
    {
        return new DO.Order()
        {
            Id = s.ToIntNullable("Id") ?? throw new FormatException("can't convert id"),
            Description = (string?)s.Element("Description") ?? "",
            Address = (string?)s.Element("Address") ?? null,
            Latitude = s.ToDoubleNullable("Latitude") ?? throw new FormatException("can't convert Latitude"),
            Longitude = s.ToDoubleNullable("Longitude") ?? throw new FormatException("can't convert Longitude"),
            CustomerName = (string?)s.Element("CustomerName") ?? null,
            CustomerPhone = (string?)s.Element("CustomerPhone") ?? null,
            Volume = s.ToDoubleNullable("Volume") ?? throw new FormatException("can't convert Volume"),
            Weight = s.ToDoubleNullable("Weight") ?? throw new FormatException("can't convert Weight"),
            CreatedAt = s.ToDateTimeNullable("CreatedAt") ?? throw new FormatException("can't convert CreatedAt"),
            IsHot = (bool?)s.Element("IsHot") ?? false,
            Type = s.ToEnumNullable<OrderType>("Type") ?? throw new FormatException("can't convert Type"),

        };
    }
    public static XElement createOrderElement(Order order)
    {
        XElement orderElem = new XElement("Order",
            new XElement("Id", order.Id),
            new XElement("Description", order.Description),
            new XElement("Address", order.Address),
            new XElement("Latitude", order.Latitude),
            new XElement("Longitude", order.Longitude),
            new XElement("CustomerName", order.CustomerName),
            new XElement("CustomerPhone", order.CustomerPhone),
            new XElement("Volume", order.Volume),
            new XElement("Weight", order.Weight),
            new XElement("CreatedAt", order.CreatedAt),
            new XElement("IsHot", order.IsHot),
            new XElement("Type", order.Type.ToString())
            );
        return orderElem;
    }

    public void Create(Order item)
    {
        List<Order> orders =
            XMLTools.LoadListFromXMLSerializer<Order>(Config.s_orders_xml);

        int newId = Config.NextOrderId;
        Order copy = item with { Id = newId };

        ordersRootElem.Add(createOrderElement(item));
        XMLTools.SaveListToXMLElement(ordersRootElem, Config.s_orders_xml);
    }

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
