// DalList/OrderImplementation.cs
using System;
using System.Collections.Generic;
using DalApi;
using DO;

namespace Dal;

/// <summary>
/// DAL list-based implementation for <see cref="Order"/> entities.
/// </summary>
internal class OrderImplementation : IOrder
{
    public void Create(Order item)
    {
        if (item.Id != 0 && DataSource.Orders.Exists(order => order.Id == item.Id))
            throw new Exception($"Order with ID={item.Id} already exists");

        int id = item.Id != 0 ? item.Id : Config.NextOrderId;

        if (DataSource.Orders.Exists(order => order.Id == id))
            throw new Exception($"Order with ID={id} already exists");

        Order copy = item with { Id = id };
        DataSource.Orders.Add(copy);
    }

    public Order? Read(int id) => DataSource.Orders.FirstOrDefault(order => order.Id == id);//Stage 2
    //Stage 2
    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null) =>
    filter is null ? DataSource.Orders
                   : DataSource.Orders.Where(filter);


    public void Update(Order item)
    {
        int index = DataSource.Orders.FindIndex(order => order.Id == item.Id);
        if (index < 0)
            throw new Exception($"Order with ID={item.Id} not found");

        DataSource.Orders[index] = item;
    }

    public void Delete(int id)
    {
        bool removed = DataSource.Orders.RemoveAll(order => order.Id == id) > 0;
        if (!removed)
            throw new Exception($"Order with ID={id} not found");
    }

    public void DeleteAll() => DataSource.Orders.Clear();

    //Stage 2
    public Order? Read(Func<Order, bool>? filter = null) =>
        filter is null
        ? DataSource.Orders.FirstOrDefault()
        : DataSource.Orders.FirstOrDefault(filter);
        
}
