
namespace Dal;
using DalApi;
using DO;
public class DeliveryImplementation : IDelivery
{
    public void Create(Delivery item) {
        if (DataSource.Deliveries.Find(d => d.Id == item.Id) != null)
        {
            throw new Exception($"Delivery with ID={item.Id} already exists");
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
            throw new Exception($"The id is null");
        }
        if(DataSource.Deliveries.Find(d => d.Id == id) == null)
        {
            throw new Exception($"Delivery with ID={id} not found");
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
            throw new Exception($"The Id is null");
        }
        else
        {
            if (DataSource.Deliveries.Find(d => d.Id == id) == null)
            {
                throw new Exception($"Delivery with ID={id} not found");
            }
             return DataSource.Deliveries.Find(d => d.Id == id);
        }
    }
    public List<Delivery> ReadAll()
    {
        return DataSource.Deliveries;
    }
    public void Update(Delivery item)
    {

        int index = DataSource.Deliveries.FindIndex(d => d.Id == item.Id);
        if (index == -1)
        {
            throw new Exception($"Delivery with ID={item.Id} not found");
        }
        DataSource.Deliveries[index] = item;

    }
       



}

