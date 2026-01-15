using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace Dal;

internal class OrderImplementation : IOrder
{
    private const string ORDERS_XML = "orders.xml";

    // Helper: convert XElement -> DO.Order
    private static Order GetOrderFromElement(XElement e) =>
    new Order(
      Id: (int)(e.Element("Id") ?? throw new FormatException("Id missing")),
      Type: (OrderType)Enum.Parse(typeof(OrderType), (string?)e.Element("Type") ?? "Unknown"),
      Description: (string?)e.Element("Description"),
      Address: (string?)e.Element("Address") ?? "",
      Latitude: (double?)e.Element("Latitude") ?? 0,
      Longitude: (double?)e.Element("Longitude") ?? 0,
      CustomerName: (string?)e.Element("CustomerName") ?? "",
      CustomerPhone: (string?)e.Element("CustomerPhone") ?? "",
      Volume: (double?)e.Element("Volume") ?? 0,
      Weight: (double?)e.Element("Weight") ?? 0,
      IsHot: (bool?)e.Element("IsHot") ?? false,
      CreatedAt: (DateTime?)e.Element("CreatedAt") ?? DateTime.MinValue
    );

    // Helper: convert DO.Order -> XElement
    private static XElement CreateOrderElement(Order o) =>
    new XElement("Order",
      new XElement("Id", o.Id),
      new XElement("Type", o.Type),
      new XElement("Description", o.Description),
      new XElement("Address", o.Address),
      new XElement("Latitude", o.Latitude),
      new XElement("Longitude", o.Longitude),
      new XElement("CustomerName", o.CustomerName),
      new XElement("CustomerPhone", o.CustomerPhone),
      new XElement("Volume", o.Volume),
      new XElement("Weight", o.Weight),
      new XElement("IsHot", o.IsHot),
      new XElement("CreatedAt", o.CreatedAt)
    );
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Create(Order item)
    {
        XElement root = XMLTools.LoadListFromXMLElement(ORDERS_XML);

        int newId = XMLTools.GetAndIncreaseConfigIntVal("data-config.xml", "NextOrderId");
        Order copy = item with { Id = newId };

        root.Add(CreateOrderElement(copy));
        XMLTools.SaveListToXMLElement(root, ORDERS_XML);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(int id)
    {
        XElement root = XMLTools.LoadListFromXMLElement(ORDERS_XML);

        XElement? elem = root.Elements("Order")
                  .FirstOrDefault(e => (int?)e.Element("Id") == id);

        return elem is null ? null : GetOrderFromElement(elem);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(Func<Order, bool> filter)
    {
        XElement root = XMLTools.LoadListFromXMLElement(ORDERS_XML);

        return root.Elements("Order")
             .Select(GetOrderFromElement)
             .FirstOrDefault(filter);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null)
    {
        XElement root = XMLTools.LoadListFromXMLElement(ORDERS_XML);

        var query = root.Elements("Order").Select(GetOrderFromElement);
        return filter is null ? query : query.Where(filter);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Order item)
    {
        XElement root = XMLTools.LoadListFromXMLElement(ORDERS_XML);

        XElement? elem = root.Elements("Order")
                  .FirstOrDefault(e => (int?)e.Element("Id") == item.Id);

        if (elem is null)
            throw new DalDoesNotExistException($"Order with ID={item.Id} does not exist");

        elem.ReplaceWith(CreateOrderElement(item));
        XMLTools.SaveListToXMLElement(root, ORDERS_XML);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        XElement root = XMLTools.LoadListFromXMLElement(ORDERS_XML);

        XElement? elem = root.Elements("Order")
                  .FirstOrDefault(e => (int?)e.Element("Id") == id);

        if (elem is null)
            throw new DalDoesNotExistException($"Order with ID={id} does not exist");

        elem.Remove();
        XMLTools.SaveListToXMLElement(root, ORDERS_XML);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        // just save an empty root
        XMLTools.SaveListToXMLElement(new XElement("Orders"), ORDERS_XML);
    }
}