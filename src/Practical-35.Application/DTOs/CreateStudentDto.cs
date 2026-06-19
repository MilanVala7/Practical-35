namespace Practical_35.Application.DTOs;

/// <summary>
/// Input model used when adding a new student to the system.
/// </summary>
public class CreateStudentDto
{
    /// <summary>Gets or sets the student's full name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the student's email address.</summary>
    public required string Email { get; set; }

    /// <summary>Gets or sets the student's enrollment date.</summary>
    public DateTime EnrollmentDate { get; set; }

    /// <summary>Gets or sets the student's initial grade.</summary>
    public Grade Grade { get; set; }
}
