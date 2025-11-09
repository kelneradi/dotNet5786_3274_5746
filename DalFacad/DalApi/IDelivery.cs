using System.Collections.Generic;
using DO;

namespace DalApi;

/// <summary>
/// CRUD interface for delivery entities.
/// </summary>
public interface IDelivery
{
    void Create(Delivery item);

    Delivery? Read(int id);

    List<Delivery> ReadAll();

    void Update(Delivery item);

    void Delete(int id);

    void DeleteAll();
}





