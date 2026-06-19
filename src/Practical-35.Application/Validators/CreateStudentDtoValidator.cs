namespace Practical_35.Application.Validators;

/// <summary>
/// Validates input data when creating a new student.
/// </summary>
public class CreateStudentDtoValidator : AbstractValidator<CreateStudentDto>
{
    /// <summary>Initializes a new instance of <see cref="CreateStudentDtoValidator"/> with all rules.</summary>
    public CreateStudentDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(150).WithMessage("Email must not exceed 150 characters.");

        RuleFor(x => x.EnrollmentDate)
            .NotEqual(default(DateTime)).WithMessage("Enrollment date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Enrollment date cannot be in the future.");

        RuleFor(x => x.Grade)
            .IsInEnum().WithMessage("Grade must be a valid value (A, B, C, D, or F).");
    }
}
