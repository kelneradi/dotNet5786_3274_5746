namespace Dal;
using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Xml.Linq;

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
        XElement ordersRootElem = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);
        XElement? exist = ordersRootElem.Elements()
            .FirstOrDefault(st => (int?)st.Element("Id") == item.Id);

        if (exist != null)
            throw new DO.DalAlreadyExistsException($"Order with ID={item.Id} already exists");

        ordersRootElem.Add(createOrderElement(item));
        XMLTools.SaveListToXMLElement(ordersRootElem, Config.s_orders_xml);
    }

    public void Delete(int id)
    {
        XElement ordersRootElem = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);
        XElement? toDelete = ordersRootElem.Elements()
            .FirstOrDefault(st => (int?)st.Element("Id") == id);
        if (toDelete == null)
            throw new DO.DalDoesNotExistException($"Order with ID={id} does Not exist");
        toDelete.Remove();
        XMLTools.SaveListToXMLElement(ordersRootElem, Config.s_orders_xml);
    }


    public void DeleteAll()
    {
        XElement emptyRoot = new XElement("Orders");
        XMLTools.SaveListToXMLElement(emptyRoot, Config.s_orders_xml);
    }

    public Order? Read(int id)
    {
        XElement? orderElem =
    XMLTools.LoadListFromXMLElement(Config.s_orders_xml).Elements().FirstOrDefault(st => (int?)st.Element("Id") == id);
        return orderElem is null ? null : getOrder(orderElem);
    }

    public Order? Read(Func<Order, bool> filter)
    {
        return XMLTools.LoadListFromXMLElement(Config.s_orders_xml).Elements().Select(s => getOrder(s)).FirstOrDefault(filter);
    }

    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null)
    {
        XElement ordersRootElem = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);
        IEnumerable<Order> orders = ordersRootElem
            .Elements()
            .Select(elem => getOrder(elem));
        if (filter != null)
            orders = orders.Where(filter);

        return orders;
    }


    public void Update(Order item)
    {
        XElement ordersRootElem = XMLTools.LoadListFromXMLElement(Config.s_orders_xml);

        (ordersRootElem.Elements().FirstOrDefault(st => (int?)st.Element("Id") == item.Id)
        ?? throw new DO.DalDoesNotExistException($"Order with ID={item.Id} does Not exist"))
                .Remove();

        ordersRootElem.Add(new XElement("Order", createOrderElement(item)));

        XMLTools.SaveListToXMLElement(ordersRootElem, Config.s_orders_xml);
    }
}

