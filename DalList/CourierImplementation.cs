namespace Dal;
using DalApi;
using DO;
using System;

public class CourierImplementation : ICourier
{
    public void Create(Courier item)
    {
        if (DataSource.Deliveries.Find(d => d.Id == item.Id) != null)
        {
            throw new Exception($"Courier with ID={item.Id} already exists");
        }
        else
        {
            Courier NewCourier = item with { };
            DataSource.Couriers.Add(NewCourier);
        }
    }

    public void Delete(int id)
    {
        if (DataSource.Couriers.Find(c => c.Id == id) == null)
        {
            throw new NotImplementedException($"Courier with ID={id} not found");
        }
        DataSource.Couriers.RemoveAll(c => c.Id == id);
    }

    public void DeleteAll()
    {
        DataSource.Couriers.Clear();
    }
    public Courier? Read(int id)
    {
        if (DataSource.Couriers.Find(c => c.Id == id) == null)
        {
            throw new Exception($"Courier with ID={id} not found");
        }
        return DataSource.Couriers.Find(c => c.Id == id);
    }
    public List<Courier> ReadAll()
    {
        return DataSource.Couriers;
    }
    public void Update(Courier item)
    {
            int index = DataSource.Couriers.FindIndex(c => c.Id == item.Id);
            if (index == -1)
            {
                throw new Exception($"Courier with ID={item.Id} not found");
            }
            DataSource.Couriers[index] = item;
        }
    }
    



