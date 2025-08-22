using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Api.Models
{
    public class Student
    {
        [Key]
        public int AdmissionId {  get; set; }
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        [Required]
        public int BranchId { get; set; }
        public Branch? Branch { get; set; }

        [Range(1, 6, ErrorMessage = "Year must be between 1 and 6.")]
        public int Year { get; set; }

        [Required, RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Contact number must be 10-15 digits (optional +).")]
        public string ContactNo { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Date)]
        public DateTime DOB { get; set; }

        [Required, MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string MotherName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string FatherName { get; set; } = string.Empty;

        [Required, RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Parent contact number must be 10-15 digits (optional +).")]
        public string ParentContactNo { get; set; } = string.Empty;

        // Custom validations
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DOB > DateTime.UtcNow.Date)
                yield return new ValidationResult("DOB cannot be in the future.", new[] { nameof(DOB) });

            var age = DateTime.UtcNow.Year - DOB.Year - ((DateTime.UtcNow.Date < DOB.AddYears(DateTime.UtcNow.Year - DOB.Year)) ? 1 : 0);
            if (age < 15)
                yield return new ValidationResult("Student must be at least 15 years old.", new[] { nameof(DOB) });
        }
    }

}
