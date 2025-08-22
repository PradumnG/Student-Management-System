using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Api.Models
{
    public class Branch
    {
        public int BranchId {  get; set; }
        //[Required, MaxLength(100)]
        public string BranchName { get; set; }=string.Empty;
        //[Required]
        public int CourseId { get; set; }
        public Course? Course {  get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
