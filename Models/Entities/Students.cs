namespace StudentCourseAPI.Models.Entities
{
    public class Students
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required int Level { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public ICollection<StudentCourseMapping> StudentCourses { get; set; } = new List<StudentCourseMapping>();
    }
}
