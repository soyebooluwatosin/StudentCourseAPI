using StudentCourseAPI.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace StudentCourseAPI.Models
{
    public class SearchCoursesDto
    {
        public int Id { get; set; }
        public required string courseName { get; set; }
        public required string courseCode { get; set; }
        public List<string> Students { get; set; }

    }
}
