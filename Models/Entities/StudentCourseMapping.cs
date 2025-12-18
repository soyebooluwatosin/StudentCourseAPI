namespace StudentCourseAPI.Models.Entities
{
    public class StudentCourseMapping
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Students Student { get; set; }

        public int CourseId { get; set; }
        public Courses Course { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    }
}
