using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Api.Dtos;

public record StudentReadDto(
    int AdmissionId,
    string FirstName,
    string LastName,
    int CourseId,
    string CourseName,
    int BranchId,
    string BranchName,
    int Year,
    string ContactNo,
    string Email,
    DateTime DOB,
    string Address,
    string MotherName,
    string FatherName,
    string ParentContactNo
);

public class StudentCreateDto
{
    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required] public int CourseId { get; set; }
    [Required] public int BranchId { get; set; }

    [Range(1, 6)] public int Year { get; set; }

    [Required, RegularExpression(@"^\+?\d{10,15}$")]
    public string ContactNo { get; set; } = string.Empty;

    [Required, EmailAddress] public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)] public DateTime DOB { get; set; }

    [Required, MaxLength(200)] public string Address { get; set; } = string.Empty;

    [Required, MaxLength(50)] public string MotherName { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string FatherName { get; set; } = string.Empty;

    [Required, RegularExpression(@"^\+?\d{10,15}$")]
    public string ParentContactNo { get; set; } = string.Empty;
}

public class StudentUpdateDto : StudentCreateDto { }
