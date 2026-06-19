namespace Practical_35.Infrastructure.Repositories;

/// <summary>
/// Base in-memory repository implementing generic CRUD operations for any <see cref="BaseEntity"/>.
/// </summary>
/// <typeparam name="T">The entity type managed by this repository.</typeparam>
public abstract class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    /// <summary>In-memory store shared by all operations in this instance.</summary>
    protected readonly List<T> _items = [];

    private int _nextId = 1;

    /// <summary>Adds a new entity, auto-assigning its <see cref="BaseEntity.Id"/>.</summary>
    public void Add(T entity)
    {
        entity.Id = _nextId++;
        _items.Add(entity);
    }

    /// <summary>Returns all stored entities as a read-only list.</summary>
    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    /// <summary>Returns the entity matching <paramref name="id"/>, or <c>null</c> if not found.</summary>
    public T? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);

    /// <summary>Replaces the stored entity that has the same ID as <paramref name="entity"/>.</summary>
    public void Update(T entity)
    {
        var index = _items.FindIndex(x => x.Id == entity.Id);
        if (index >= 0)
            _items[index] = entity;
    }

    /// <summary>Removes the entity with the given <paramref name="id"/> from the store.</summary>
    public void Delete(int id) => _items.RemoveAll(x => x.Id == id);

    /// <summary>Returns <c>true</c> if an entity with the given <paramref name="id"/> exists in the store.</summary>
    public bool Exists(int id) => _items.Any(x => x.Id == id);
}
