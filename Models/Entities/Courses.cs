using System.ComponentModel.DataAnnotations;

namespace StudentCourseAPI.Models.Entities
{
    public class Courses
    {
        public int Id { get; set; }
        public required string courseName { get; set; }

        [MinLength(6), MaxLength(6),]
        public required string courseCode{ get; set; }
        public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
        public ICollection<StudentCourseMapping> StudentCourses { get; set; } = new List<StudentCourseMapping>();
    }
}
