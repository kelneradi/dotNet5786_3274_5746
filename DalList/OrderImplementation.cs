using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Dal;

/// <summary>
/// DAL list-based implementation for <see cref="Order"/> entities.
/// </summary>
internal class OrderImplementation : IOrder
{
    /// <summary>
    /// Creates a new order. Throws if the order ID already exists.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public int Create(Order item)
    {
        // If the caller passed Id = 0 – allocate a new running ID from Config
        int newId = item.Id == 0 ? Config.NextOrderId : item.Id;

        // Check for duplicate ID before inserting (Stage 2)
        if (DataSource.Orders.Exists(order => order.Id == newId))
            throw new DalAlreadyExistsException($"Order with ID={newId} already exists");

        // Create a copy with the allocated ID and save it
        Order copy = item with { Id = newId };

        DataSource.Orders.Add(copy);
        return copy.Id;
    }


    /// <summary>
    /// Reads an order by its unique ID. Returns null if not found.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(int id) =>
        DataSource.Orders.FirstOrDefault(order => order.Id == id);

    /// <summary>
    /// Reads the first order that matches the given predicate.
    /// Required for: T? Read(Func&lt;T, bool&gt; filter)
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Order? Read(Func<Order, bool> filter) =>
        DataSource.Orders.FirstOrDefault(filter);

    /// <summary>
    /// Reads all orders, optionally filtered by a predicate
    /// Required for: IEnumerable&lt;T&gt; ReadAll(Func&lt;T, bool&gt;? filter = null)
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Order> ReadAll(Func<Order, bool>? filter = null) =>
        filter is null
            ? DataSource.Orders.Select(order => order)     // Return all orders
            : DataSource.Orders.Where(filter);             // Return filtered results

    /// <summary>
    /// Updates an existing order. Throws if the order does not exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Order item)
    {
        // Locate the order by ID
        int index = DataSource.Orders.FindIndex(order => order.Id == item.Id);

        if (index < 0)
            throw new Exception($"Order with ID={item.Id} not found");

        // Replace the existing order
        DataSource.Orders[index] = item;
    }

    /// <summary>
    /// Deletes an order by its ID. Throws if no order was removed.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        bool removed = DataSource.Orders.RemoveAll(order => order.Id == id) > 0;

        if (!removed)
            throw new Exception($"Order with ID={id} not found");
    }

    /// <summary>
    /// Deletes all orders from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll() => DataSource.Orders.Clear();
}
