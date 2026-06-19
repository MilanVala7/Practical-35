namespace Practical_35.Domain.Interfaces;

/// <summary>
/// Generic CRUD repository contract for all domain entities.
/// </summary>
/// <typeparam name="T">An entity type that extends <see cref="BaseEntity"/>.</typeparam>
public interface IGenericRepository<T> where T : BaseEntity
{
    /// <summary>Adds a new entity to the store.</summary>
    void Add(T entity);

    /// <summary>Returns all entities as a read-only list.</summary>
    IReadOnlyList<T> GetAll();

    /// <summary>Returns the entity with the given <paramref name="id"/>, or <c>null</c> if not found.</summary>
    T? GetById(int id);

    /// <summary>Persists changes made to an existing entity.</summary>
    void Update(T entity);

    /// <summary>Removes the entity with the given <paramref name="id"/>.</summary>
    void Delete(int id);

    /// <summary>Returns <c>true</c> if an entity with the given <paramref name="id"/> exists.</summary>
    bool Exists(int id);
}
