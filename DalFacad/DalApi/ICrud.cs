using System.Collections.Generic;

namespace DalApi;
public interface ICrud<T>
{
    /// <summary>
    /// Inserts a new entity.
    /// </summary>
    void Create(T item);

    /// <summary>
    /// Retrieves an entity by its identifier.
    /// </summary>
    T? Read(int id);

    T? Read(Func<T, bool> filter); //Stage 2

    /// <summary>
    /// Retrieves all entities.
    ////// Retrieves all entities with an optional filter.
    /// </summary>
    IEnumerable<T> ReadAll(Func<T, bool>? filter = null); //Stage 2


    /// <summary>
    /// Replaces the stored entity having the same identifier as <paramref name="item"/>.
    /// </summary>
    void Update(T item);

    /// <summary>
    /// Deletes the entity with the specified identifier.
    /// </summary>
    void Delete(int id);

    /// <summary>
    /// Deletes all entities of the type.
    /// </summary>
    void DeleteAll();
}
