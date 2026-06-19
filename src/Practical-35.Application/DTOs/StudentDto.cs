namespace Practical_35.Application.DTOs;

/// <summary>
/// Read model returned to the UI layer when querying student data.
/// </summary>
public class StudentDto
{
    /// <summary>Gets or sets the student's unique identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the student's full name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the student's email address.</summary>
    public required string Email { get; set; }

    /// <summary>Gets or sets the date the student enrolled.</summary>
    public DateTime EnrollmentDate { get; set; }

    /// <summary>Gets or sets the student's current grade.</summary>
    public Grade Grade { get; set; }
}
