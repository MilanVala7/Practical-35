namespace Practical_35.Application.Validators;

/// <summary>
/// Validates input data when updating a student's grade.
/// </summary>
public class UpdateGradeDtoValidator : AbstractValidator<UpdateGradeDto>
{
    /// <summary>Initializes a new instance of <see cref="UpdateGradeDtoValidator"/> with all rules.</summary>
    public UpdateGradeDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Student ID must be greater than 0.");

        RuleFor(x => x.Grade)
            .IsInEnum().WithMessage("Grade must be a valid value (A, B, C, D, or F).");
    }
}
