namespace Practical_35.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of <see cref="IStudentRepository"/>.
/// Extends <see cref="GenericRepository{T}"/> with student-specific queries.
/// </summary>
public class InMemoryStudentRepository : GenericRepository<Student>, IStudentRepository
{
    /// <summary>
    /// Returns <c>true</c> if a student with the given <paramref name="email"/> already exists (case-insensitive).
    /// </summary>
    public bool ExistsByEmail(string email) =>
        _items.Any(s => s.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
}
