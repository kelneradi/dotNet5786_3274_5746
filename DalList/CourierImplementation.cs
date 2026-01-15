using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Dal;

/// <summary>
/// DAL list-based implementation for <see cref="Courier"/> entities.
/// </summary>
internal class CourierImplementation : ICourier
{
    /// <summary>
    /// Creates a new courier. Throws if the courier ID already exists.
    /// </summary>
    /// 
    [MethodImpl(MethodImplOptions.Synchronized)]
    public int Create(Courier item)
    {
        // Check for duplicate ID before inserting (Stage 2)
        if (DataSource.Couriers.Exists(courier => courier.Id == item.Id))
            throw new DalAlreadyExistsException($"Courier with ID={item.Id} already exists");

        DataSource.Couriers.Add(item);
        return item.Id;
    }

    /// <summary>
    /// Reads a courier by its unique ID. Returns null if not found.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(int id) =>
        DataSource.Couriers.FirstOrDefault(courier => courier.Id == id);

    /// <summary>
    /// Reads the first courier that matches the given predicate.
    /// Required for: T? Read(Func&lt;T, bool&gt; filter)
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(Func<Courier, bool> filter) =>
        DataSource.Couriers.FirstOrDefault(filter);

    /// <summary>
    /// Reads all couriers, optionally filtered by a predicate.
    /// Required for: IEnumerable&lt;T&gt; ReadAll(Func&lt;T, bool&gt;? filter = null)
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? filter = null) =>
        filter is null
            ? DataSource.Couriers.Select(courier => courier)   // Return all couriers
            : DataSource.Couriers.Where(filter);               // Return filtered results

    /// <summary>
    /// Updates an existing courier. Throws if the courier does not exist.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Update(Courier item)
    {
        // Locate the courier by ID
        int index = DataSource.Couriers.FindIndex(courier => courier.Id == item.Id);

        if (index < 0)
            throw new Exception($"Courier with ID={item.Id} not found");

        // Replace the existing courier
        DataSource.Couriers[index] = item;
    }

    /// <summary>
    /// Deletes a courier by its ID. Throws if no courier was removed.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void Delete(int id)
    {
        bool removed = DataSource.Couriers.RemoveAll(courier => courier.Id == id) > 0;

        if (!removed)
            throw new Exception($"Courier with ID={id} not found");
    }

    /// <summary>
    /// Deletes all couriers from the data source.
    /// </summary>
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll() => DataSource.Couriers.Clear();
}
