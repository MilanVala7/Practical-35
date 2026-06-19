namespace Practical_35.Application.Tests.Services;

/// <summary>
/// Unit tests for <see cref="StudentService"/>.
/// All dependencies are mocked — no Infrastructure or storage involved.
/// </summary>
public class StudentServiceTests
{
    private readonly Mock<IStudentRepository> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly Mock<IValidator<CreateStudentDto>> _mockCreateValidator;
    private readonly Mock<IValidator<UpdateGradeDto>> _mockUpdateValidator;
    private readonly Mock<ILogger<StudentService>> _mockLogger;
    private readonly StudentService _sut;

    public StudentServiceTests()
    {
        _mockRepo = new Mock<IStudentRepository>();
        _mockMapper = new Mock<IMapper>();
        _mockCreateValidator = new Mock<IValidator<CreateStudentDto>>();
        _mockUpdateValidator = new Mock<IValidator<UpdateGradeDto>>();
        _mockLogger = new Mock<ILogger<StudentService>>();

        _sut = new StudentService(
            _mockRepo.Object,
            _mockMapper.Object,
            _mockCreateValidator.Object,
            _mockUpdateValidator.Object,
            _mockLogger.Object);
    }

    // ─── Add ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that a valid DTO results in the student being added to the repository.
    /// </summary>
    [Fact]
    public void Add_WithValidDto_AddsStudentToRepository()
    {
        // Arrange
        var dto = new CreateStudentDto { Name = "Alice", Email = "alice@test.com", EnrollmentDate = DateTime.UtcNow.AddDays(-1), Grade = Grade.A };
        var student = new Student { Name = dto.Name, Email = dto.Email };

        _mockCreateValidator.Setup(v => v.Validate(dto)).Returns(new FluentValidation.Results.ValidationResult());
        _mockRepo.Setup(r => r.ExistsByEmail(dto.Email)).Returns(false);
        _mockMapper.Setup(m => m.Map<Student>(dto)).Returns(student);

        // Act
        _sut.Add(dto);

        // Assert
        _mockRepo.Verify(r => r.Add(student), Times.Once);
    }

    /// <summary>
    /// Verifies that a DTO with an invalid email throws a ValidationException before touching the repository.
    /// </summary>
    [Fact]
    public void Add_WithInvalidEmail_ThrowsValidationException()
    {
        // Arrange
        var dto = new CreateStudentDto { Name = "Bob", Email = "not-an-email", EnrollmentDate = DateTime.UtcNow.AddDays(-1), Grade = Grade.B };
        var failures = new[] { new FluentValidation.Results.ValidationFailure("Email", "A valid email address is required.") };

        _mockCreateValidator.Setup(v => v.Validate(dto))
            .Returns(new FluentValidation.Results.ValidationResult(failures));

        // Act
        var act = () => _sut.Add(dto);

        // Assert
        act.Should().Throw<FluentValidation.ValidationException>();
        _mockRepo.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
    }

    /// <summary>
    /// Verifies that adding a student with a duplicate email throws InvalidOperationException.
    /// </summary>
    [Fact]
    public void Add_WithDuplicateEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        var dto = new CreateStudentDto { Name = "Carol", Email = "carol@test.com", EnrollmentDate = DateTime.UtcNow.AddDays(-1), Grade = Grade.C };

        _mockCreateValidator.Setup(v => v.Validate(dto)).Returns(new FluentValidation.Results.ValidationResult());
        _mockRepo.Setup(r => r.ExistsByEmail(dto.Email)).Returns(true);

        // Act
        var act = () => _sut.Add(dto);

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("*carol@test.com*");
        _mockRepo.Verify(r => r.Add(It.IsAny<Student>()), Times.Never);
    }

    // ─── GetById ────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that an existing student ID returns the mapped DTO.
    /// </summary>
    [Fact]
    public void GetById_WithExistingId_ReturnsMappedDto()
    {
        // Arrange
        var student = new Student { Name = "Dave", Email = "dave@test.com" };
        student.Id = 1;
        var dto = new StudentDto { Id = 1, Name = "Dave", Email = "dave@test.com", Grade = Grade.B };

        _mockRepo.Setup(r => r.GetById(1)).Returns(student);
        _mockMapper.Setup(m => m.Map<StudentDto>(student)).Returns(dto);

        // Act
        var result = _sut.GetById(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Dave");
    }

    /// <summary>
    /// Verifies that a non-existent student ID returns null without throwing.
    /// </summary>
    [Fact]
    public void GetById_WithNonExistentId_ReturnsNull()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetById(99)).Returns((Student?)null);

        // Act
        var result = _sut.GetById(99);

        // Assert
        result.Should().BeNull();
    }

    // ─── UpdateGrade ────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that a valid grade update on an existing student calls repository Update with the new grade applied.
    /// </summary>
    [Fact]
    public void UpdateGrade_WithValidDto_CallsRepositoryUpdateWithNewGrade()
    {
        // Arrange
        var dto = new UpdateGradeDto { Id = 1, Grade = Grade.A };
        var student = new Student { Name = "Eve", Email = "eve@test.com" };
        student.Id = 1;
        student.Grade = Grade.C;

        _mockUpdateValidator.Setup(v => v.Validate(dto)).Returns(new FluentValidation.Results.ValidationResult());
        _mockRepo.Setup(r => r.GetById(1)).Returns(student);

        // Act
        _sut.UpdateGrade(dto);

        // Assert
        student.Grade.Should().Be(Grade.A);
        _mockRepo.Verify(r => r.Update(student), Times.Once);
    }

    /// <summary>
    /// Verifies that UpdateGrade throws KeyNotFoundException when the student does not exist.
    /// </summary>
    [Fact]
    public void UpdateGrade_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var dto = new UpdateGradeDto { Id = 42, Grade = Grade.A };

        _mockUpdateValidator.Setup(v => v.Validate(dto)).Returns(new FluentValidation.Results.ValidationResult());
        _mockRepo.Setup(r => r.GetById(42)).Returns((Student?)null);

        // Act
        var act = () => _sut.UpdateGrade(dto);

        // Assert
        act.Should().Throw<KeyNotFoundException>().WithMessage("*42*");
    }

    // ─── Delete ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that deleting an existing student calls the repository Delete method once.
    /// </summary>
    [Fact]
    public void Delete_WithExistingId_CallsRepositoryDelete()
    {
        // Arrange
        _mockRepo.Setup(r => r.Exists(1)).Returns(true);

        // Act
        _sut.Delete(1);

        // Assert
        _mockRepo.Verify(r => r.Delete(1), Times.Once);
    }

    /// <summary>
    /// Verifies that deleting a non-existent student throws KeyNotFoundException without calling repository Delete.
    /// </summary>
    [Fact]
    public void Delete_WithNonExistentId_ThrowsKeyNotFoundException()
    {
        // Arrange
        _mockRepo.Setup(r => r.Exists(99)).Returns(false);

        // Act
        var act = () => _sut.Delete(99);

        // Assert
        act.Should().Throw<KeyNotFoundException>().WithMessage("*99*");
        _mockRepo.Verify(r => r.Delete(It.IsAny<int>()), Times.Never);
    }

    // ─── GetAll ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that GetAll returns an empty list when no students are stored.
    /// </summary>
    [Fact]
    public void GetAll_WhenNoStudentsExist_ReturnsEmptyList()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAll()).Returns([]);
        _mockMapper.Setup(m => m.Map<IReadOnlyList<StudentDto>>(It.IsAny<IReadOnlyList<Student>>())).Returns([]);

        // Act
        var result = _sut.GetAll();

        // Assert
        result.Should().BeEmpty();
    }
}
