namespace Practical_35.Application.Mappings;

/// <summary>
/// AutoMapper profile that defines mappings between <see cref="Student"/> and its DTOs.
/// </summary>
public class StudentMappingProfile : Profile
{
    /// <summary>Initializes a new instance of <see cref="StudentMappingProfile"/> and registers all maps.</summary>
    public StudentMappingProfile()
    {
        CreateMap<Student, StudentDto>();
        CreateMap<CreateStudentDto, Student>();
    }
}
