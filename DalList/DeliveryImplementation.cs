
using System;
using System.Collections.Generic;
using DalApi;
using DO;

namespace Dal;

/// <summary>
/// DAL list-based implementation for <see cref="Delivery"/> entities.
/// </summary>
internal class DeliveryImplementation : IDelivery
{
    public void Create(Delivery item)
    {
        int id = item.Id != 0 ? item.Id : Config.NextDeliveryId;

        if (DataSource.Deliveries.Exists(delivery => delivery.Id == id))
            throw new Exception($"Delivery with ID={id} already exists");

        Delivery copy = item with { Id = id };
        DataSource.Deliveries.Add(copy);
    }

    public Delivery? Read(int id) => DataSource.Deliveries.FirstOrDefault(delivery => delivery.Id == id);//Stage 2
    
    
    public Delivery? Read(Func<Delivery, bool>? filter = null) =>   //Stage 2
        filter is null
        ? DataSource.Deliveries.FirstOrDefault()
        : DataSource.Deliveries.FirstOrDefault(filter);

    public List<Delivery> ReadAll() => new(DataSource.Deliveries);

    public void Update(Delivery item)
    {
        int index = DataSource.Deliveries.FindIndex(delivery => delivery.Id == item.Id);
        if (index < 0)
            throw new Exception($"Delivery with ID={item.Id} not found");

        DataSource.Deliveries[index] = item;
    }

    public void Delete(int id)
    {
        bool removed = DataSource.Deliveries.RemoveAll(delivery => delivery.Id == id) > 0;
        if (!removed)
            throw new Exception($"Delivery with ID={id} not found");
    }

    public void DeleteAll() => DataSource.Deliveries.Clear();
}

