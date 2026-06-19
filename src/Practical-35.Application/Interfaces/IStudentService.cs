namespace Practical_35.Application.Interfaces;

/// <summary>
/// Defines the use-case operations for managing students.
/// </summary>
public interface IStudentService
{
    /// <summary>Adds a new student using the provided data.</summary>
    void Add(CreateStudentDto dto);

    /// <summary>Returns all students as a read-only list of DTOs.</summary>
    IReadOnlyList<StudentDto> GetAll();

    /// <summary>Returns the student with the given <paramref name="id"/>, or <c>null</c> if not found.</summary>
    StudentDto? GetById(int id);

    /// <summary>Updates the grade of the student identified by <see cref="UpdateGradeDto.Id"/>.</summary>
    void UpdateGrade(UpdateGradeDto dto);

    /// <summary>Deletes the student with the given <paramref name="id"/>.</summary>
    void Delete(int id);
}
