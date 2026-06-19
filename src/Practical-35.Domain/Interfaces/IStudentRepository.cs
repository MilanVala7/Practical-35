namespace Practical_35.Domain.Interfaces;

/// <summary>
/// Repository contract for <see cref="Student"/> entities.
/// Extends the generic CRUD contract with a student-specific query.
/// </summary>
public interface IStudentRepository : IGenericRepository<Student>
{
    /// <summary>
    /// Returns <c>true</c> if a student with the given <paramref name="email"/> already exists.
    /// </summary>
    bool ExistsByEmail(string email);
}
