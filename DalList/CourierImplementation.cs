namespace Dal;
using DalApi;
using DO;
public class CourierImplementation : ICourier
{
    public void Create(Courier item)
    {
        if ((item) == null)
        {
            throw new NotImplementedException();
        }
        else
        {
            Courier NewCourier = item with { };
            DataSource.Couriers.Add(NewCourier);
        }
    }

    public void Delete(int id)
    {
        if (id == 0)
        {
            throw new NotImplementedException();
        }
        DataSource.Couriers.RemoveAll(c => c.Id == id);
    }
    public void DeleteAll()
    {
        DataSource.Couriers.Clear();
    }
    public Courier? Read(int id)
    {
        if (id == 0)
        {
            throw new NotImplementedException();
        }
        return DataSource.Couriers.Find(c => c.Id == id);
    }
    public List<Courier> ReadAll()
    {
        return DataSource.Couriers;
    }
    public void Update(Courier item)
    {
        if (item == null)
        {
            throw new NotImplementedException();
        }
        else
        {
            int index = DataSource.Couriers.FindIndex(c => c.Id == item.Id);
            if (index == -1)
            {
                throw new NotImplementedException();
            }
            DataSource.Couriers[index] = item;
        }
    }
}


