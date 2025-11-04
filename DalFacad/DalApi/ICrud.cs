// DalFacade/DalApi/ICrud.cs
namespace DalApi;
public interface ICrud<T>
{
    /// <summary>
    /// Inserts a new entity and returns its identifier.
    /// In Stage 1, if the entity's Id is 0, the DAL allocates a running Id.
    int Create(T item);

    /// <summary>
    /// Retrieves an entity by its identifier.
    /// Implementations may return null (or throw) when not found in later stages.
    T? Read(int id);

    /// <summary>
    /// Retrieves entities. When <paramref name="predicate"/> is null,
    /// returns a copy of all entities; otherwise returns only matches.
    IEnumerable<T> ReadAll(System.Func<T, bool>? predicate = null);

    /// <summary>
    /// Replaces the stored entity having the same identifier as <paramref name="item"/>.
    void Update(T item);

    /// <summary>
    /// Deletes the entity with the specified identifier.
    void Delete(int id);
}
