
namespace Dal;
using DalApi;
using DO;
public class DeliveryImplementation : IDelivery
{
    public void Create(Delivery item) {
        if (item == null)
        {
            throw new NotImplementedException();
        }
        else
        {
            Delivery NewDelivery = item with { };
            DataSource.Deliveries.Add(NewDelivery);
        }
    }
    public void Delete(int id)
    {
        if (id == 0)
        {
            throw new NotImplementedException();
        }
    }
    public void DeleteAll()
    {
        DataSource.Deliveries.Clear();
    }
    public Delivery? Read(int id)
    {
        if(id == 0)
        {
            throw new NotImplementedException();
        }
        else
        {
            return DataSource.Deliveries.Find(d => d.Id == id);
        }
    }
    public List<Delivery> ReadAll()
    {
        return DataSource.Deliveries;
    }
    public void Update(Delivery item)
    {
        if(item == null)
        {
            throw new NotImplementedException();
        }
        else
        {
            int index = DataSource.Deliveries.FindIndex(d => d.Id == item.Id);
            if (index == -1)
            {
                throw new NotImplementedException();
            }
            DataSource.Deliveries[index] = item;
        }
    }
       



}

