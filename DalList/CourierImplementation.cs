using System;
using System.Collections.Generic;
using DalApi;
using DO;

namespace Dal;

/// <summary>
/// DAL list-based implementation for <see cref="Courier"/> entities.
/// </summary>
internal class CourierImplementation : ICourier
{
    public void Create(Courier item)
    {
        if (DataSource.Couriers.Exists(courier => courier.Id == item.Id))
            throw new Exception($"Courier with ID={item.Id} already exists");

        DataSource.Couriers.Add(item);
    }

    public Courier? Read(int id) => DataSource.Couriers.Find(courier => courier.Id == id);

    public List<Courier> ReadAll() => new(DataSource.Couriers);

    public void Update(Courier item)
    {
        int index = DataSource.Couriers.FindIndex(courier => courier.Id == item.Id);
        if (index < 0)
            throw new Exception($"Courier with ID={item.Id} not found");

        DataSource.Couriers[index] = item;
    }

    public void Delete(int id)
    {
        bool removed = DataSource.Couriers.RemoveAll(courier => courier.Id == id) > 0;
        if (!removed)
            throw new Exception($"Courier with ID={id} not found");
    }

    public void DeleteAll() => DataSource.Couriers.Clear();
}




