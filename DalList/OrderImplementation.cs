// DalList/OrderImplementation.cs
namespace Dal;
using System;                       // for InvalidOperationException
using System.Collections.Generic;   // for List<T>, IEnumerable<T>
using DalApi;
using DO;

public class OrderImplementation : IOrder
{
    // CREATE
    // Assigns a new running Id (from Config.NextOrderId) if item.Id == 0.
    // Throws if an Order with the same Id already exists (either provided or allocated).
    // Returns the final Id that was inserted.
    public int Create(Order item)
    {
        // If client provided a non-zero Id and it already exists → throw
        if (item.Id != 0 && DataSource.Orders.Find(o => o.Id == item.Id) is not null)
            throw new InvalidOperationException($"Order with Id {item.Id} already exists.");

        // Allocate an Id if needed
        int id = item.Id != 0 ? item.Id : Config.NextOrderId;

        // Double check that the final id is not taken
        if (DataSource.Orders.Find(o => o.Id == id) is not null)
            throw new InvalidOperationException($"Order with Id {id} already exists.");

        // Insert a normalized copy (ensure Address is not null)
        DataSource.Orders.Add(item with { Id = id, Address = item.Address ?? string.Empty });
        return id;
    }

    // READ
    // Returns the Order by Id.
    // Throws if no Order with the given Id exists.
    public Order? Read(int id)
    {
        var found = DataSource.Orders.Find(o => o.Id == id);
        if (found is null)
            throw new InvalidOperationException($"Order with Id {id} doesn't exist.");
        return found;
    }

    // READ ALL
    // Returns a copy of all Orders when predicate is null.
    // When a predicate is supplied, returns only the matching ones (via List.FindAll).
    // The method signature matches ICrud<T>.
    public IEnumerable<Order> ReadAll(Func<Order, bool>? predicate = null)
    {
        if (predicate is null)
            return new List<Order>(DataSource.Orders); // return a copy, not the internal list

        // Convert Func<T,bool> to Predicate<T> to use List.FindAll
        return new List<Order>(DataSource.Orders.FindAll(new Predicate<Order>(predicate)));
    }

    // UPDATE
    // Replaces an existing Order with the same Id.
    // Throws if the target Order doesn't exist.
    public void Update(Order item)
    {
        int idx = DataSource.Orders.FindIndex(o => o.Id == item.Id);
        if (idx < 0)
            throw new InvalidOperationException($"Order with Id {item.Id} doesn't exist.");

        // Normalize fields if needed (e.g., ensure Address isn't null)
        DataSource.Orders[idx] = item with { Address = item.Address ?? string.Empty };
    }

    // DELETE
    // Removes the Order by Id.
    // Throws if no Order with the given Id exists.
    public void Delete(int id)
    {
        int removed = DataSource.Orders.RemoveAll(o => o.Id == id);
        if (removed == 0)
            throw new InvalidOperationException($"Order with Id {id} doesn't exist.");
    }
}
// Experience for github
