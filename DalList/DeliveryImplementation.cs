using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Dal;

/// <summary>
/// DAL list-based implementation for <see cref="Delivery"/> entities.
/// </summary>
internal class DeliveryImplementation : IDelivery
{
    /// <summary>
    /// Creates a new delivery. Throws if the delivery ID already exists.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public int Create(Delivery item)
    {
        // Check for duplicate ID before inserting (Stage 2)
        if (DataSource.Deliveries.Exists(delivery => delivery.Id == item.Id))
            throw new DalAlreadyExistsException($"Delivery with ID={item.Id} already exists");

        DataSource.Deliveries.Add(item);
        return item.Id;
    }

    /// <summary>
    /// Reads a delivery by its unique ID. Returns null if not found.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(int id) =>
        DataSource.Deliveries.FirstOrDefault(delivery => delivery.Id == id);

    /// <summary>
    /// Reads the first delivery that matches the given predicate.
    /// Required for: T? Read(Func&lt;T, bool&gt; filter)
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Delivery? Read(Func<Delivery, bool> filter) =>
        DataSource.Deliveries.FirstOrDefault(filter);

    /// <summary>
    /// Reads all deliveries, optionally filtered by a predicate.
    /// Required for: IEnumerable&lt;T&gt; ReadAll(Func&lt;T, bool&gt;? filter = null)
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Delivery> ReadAll(Func<Delivery, bool>? filter = null) =>
        filter is null
            ? DataSource.Deliveries.Select(delivery => delivery)   // Return all deliveries
            : DataSource.Deliveries.Where(filter);                 // Return filtered results

    /// <summary>
    /// Updates an existing delivery. Throws if the delivery does not exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Delivery item)
    {
        // Locate the delivery by ID
        int index = DataSource.Deliveries.FindIndex(delivery => delivery.Id == item.Id);

        if (index < 0)
            throw new Exception($"Delivery with ID={item.Id} not found");

        // Replace the existing delivery
        DataSource.Deliveries[index] = item;
    }

    /// <summary>
    /// Deletes a delivery by its ID. Throws if no delivery was removed.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        bool removed = DataSource.Deliveries.RemoveAll(delivery => delivery.Id == id) > 0;

        if (!removed)
            throw new Exception($"Delivery with ID={id} not found");
    }

    /// <summary>
    /// Deletes all deliveries from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll() => DataSource.Deliveries.Clear();
}
