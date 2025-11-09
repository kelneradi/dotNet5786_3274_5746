using System.Collections.Generic;
using DO;

namespace DalApi;

/// <summary>
/// CRUD interface for courier entities.
/// </summary>
public interface ICourier
{
    void Create(Courier item);

    Courier? Read(int id);

    List<Courier> ReadAll();

    void Update(Courier item);

    void Delete(int id);

    void DeleteAll();
}
