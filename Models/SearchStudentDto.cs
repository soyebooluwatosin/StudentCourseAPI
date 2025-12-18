using StudentCourseAPI.Models.Entities;

namespace StudentCourseAPI.Models
{
    public class SearchStudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<string> Courses { get; set; }
    }
}
