namespace Practical_35.Application.Services;

/// <summary>
/// Orchestrates student use cases: validates input, maps data, delegates to the repository, and logs operations.
/// </summary>
public class StudentService(
    IStudentRepository repository,
    IMapper mapper,
    IValidator<CreateStudentDto> createValidator,
    IValidator<UpdateGradeDto> updateValidator,
    ILogger<StudentService> logger) : IStudentService
{
    /// <summary>
    /// Validates and adds a new student. Throws if the email is already in use.
    /// </summary>
    public void Add(CreateStudentDto dto)
    {
        var result = createValidator.Validate(dto);
        if (!result.IsValid)
        {
            logger.LogWarning("Validation failed when adding student: {Errors}", result.ToString());
            throw new ValidationException(result.Errors);
        }

        if (repository.ExistsByEmail(dto.Email))
        {
            logger.LogWarning("Duplicate email detected: {Email}", dto.Email);
            throw new InvalidOperationException($"A student with email '{dto.Email}' already exists.");
        }

        var student = mapper.Map<Student>(dto);
        student.CreatedAt = DateTime.UtcNow;
        student.UpdatedAt = DateTime.UtcNow;

        repository.Add(student);
        logger.LogInformation("Student added: {Name} ({Email})", student.Name, student.Email);
    }

    /// <summary>Returns all students mapped to DTOs.</summary>
    public IReadOnlyList<StudentDto> GetAll()
    {
        var students = repository.GetAll();
        return mapper.Map<IReadOnlyList<StudentDto>>(students);
    }

    /// <summary>Returns a single student DTO by ID, or <c>null</c> if not found.</summary>
    public StudentDto? GetById(int id)
    {
        var student = repository.GetById(id);
        if (student is null)
        {
            logger.LogWarning("Student with ID {Id} was not found.", id);
            return null;
        }

        return mapper.Map<StudentDto>(student);
    }

    /// <summary>
    /// Validates and updates a student's grade. Throws if the student does not exist.
    /// </summary>
    public void UpdateGrade(UpdateGradeDto dto)
    {
        var result = updateValidator.Validate(dto);
        if (!result.IsValid)
        {
            logger.LogWarning("Validation failed when updating grade: {Errors}", result.ToString());
            throw new ValidationException(result.Errors);
        }

        var student = repository.GetById(dto.Id)
            ?? throw new KeyNotFoundException($"Student with ID {dto.Id} was not found.");

        student.Grade = dto.Grade;
        student.UpdatedAt = DateTime.UtcNow;

        repository.Update(student);
        logger.LogInformation("Grade updated for student ID {Id} to {Grade}.", dto.Id, dto.Grade);
    }

    /// <summary>
    /// Deletes a student by ID. Throws if the student does not exist.
    /// </summary>
    public void Delete(int id)
    {
        if (!repository.Exists(id))
        {
            logger.LogWarning("Delete failed — student with ID {Id} not found.", id);
            throw new KeyNotFoundException($"Student with ID {id} was not found.");
        }

        repository.Delete(id);
        logger.LogInformation("Student with ID {Id} deleted.", id);
    }
}
