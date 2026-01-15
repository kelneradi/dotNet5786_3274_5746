namespace Dal;
using DalApi;
using DO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

internal class CourierImplementation : ICourier
{
    [MethodImpl(MethodImplOptions.Synchronized)]
    public int Create(Courier item)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        if (list.Exists(c => c.Id == item.Id))
            throw new DalAlreadyExistsException($"Courier with ID={item.Id} already exists");
        list.Add(item);
        XMLTools.SaveListToXMLSerializer(list, Config.s_couriers_xml);
        return item.Id;
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(int id)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        return list.FirstOrDefault(c => c.Id == id);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public Courier? Read(Func<Courier, bool> filter)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        return list.FirstOrDefault(filter);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public IEnumerable<Courier> ReadAll(Func<Courier, bool>? filter = null)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        return filter == null ? list : list.Where(filter);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]

    public async Task Update(Courier item)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);

        int removed = list.RemoveAll(c => c.Id == item.Id);
        if (removed == 0)
            throw new DalDoesNotExistException($"Courier with ID={item.Id} does Not exist");

        list.Add(item);
        XMLTools.SaveListToXMLSerializer(list, Config.s_couriers_xml);
    }
    /* public void Update(Courier item)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);

        int removed = list.RemoveAll(c => c.Id == item.Id);
        if (removed == 0)
            throw new DalDoesNotExistException($"Courier with ID={item.Id} does Not exist");

        list.Add(item);
        XMLTools.SaveListToXMLSerializer(list, Config.s_couriers_xml);
    }*/
    [MethodImpl(MethodImplOptions.Synchronized)]

    public void Delete(int id)
    {
        var list = XMLTools.LoadListFromXMLSerializer<Courier>(Config.s_couriers_xml);
        if (list.RemoveAll(c => c.Id == id) == 0)
            throw new DalDoesNotExistException($"Courier with ID={id} does Not exist");
        XMLTools.SaveListToXMLSerializer(list, Config.s_couriers_xml);
    }
    [MethodImpl(MethodImplOptions.Synchronized)]
    public void DeleteAll()
    {
        XMLTools.SaveListToXMLSerializer(new List<Courier>(), Config.s_couriers_xml);
    }
    
}

