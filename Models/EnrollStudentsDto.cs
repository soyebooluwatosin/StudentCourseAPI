namespace StudentCourseAPI.Models
{
    public class EnrollStudentsDto
    {
        public int StudentId { get; set; }
        public List<int>CourseIds { get; set; }
    }
}
