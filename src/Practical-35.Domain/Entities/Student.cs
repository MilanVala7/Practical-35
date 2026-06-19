namespace Practical_35.Domain.Entities;

/// <summary>
/// Represents a student enrolled in the system.
/// </summary>
public class Student : BaseEntity
{
    /// <summary>Gets or sets the student's full name.</summary>
    public required string Name { get; set; }

    /// <summary>Gets or sets the student's email address.</summary>
    public required string Email { get; set; }

    /// <summary>Gets or sets the date the student enrolled.</summary>
    public DateTime EnrollmentDate { get; set; }

    /// <summary>Gets or sets the student's current grade.</summary>
    public Grade Grade { get; set; }
}
