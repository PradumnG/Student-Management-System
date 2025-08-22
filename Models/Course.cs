
using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;
namespace StudentManagement.Api.Models
{
    public class Course
    {
        public int CourseId {  get; set; }
        //[Required, MaxLength(100)]
        public string CourseName { get; set; }  = string.Empty;
        public ICollection<Branch> Branches { get; set; } = new List<Branch>();
    }
}
