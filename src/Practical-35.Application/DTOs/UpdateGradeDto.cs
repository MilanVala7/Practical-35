namespace Practical_35.Application.DTOs;

/// <summary>
/// Input model used when updating a student's grade.
/// </summary>
public class UpdateGradeDto
{
    /// <summary>Gets or sets the identifier of the student whose grade will be updated.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the new grade to assign.</summary>
    public Grade Grade { get; set; }
}
