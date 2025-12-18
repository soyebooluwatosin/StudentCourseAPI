using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCourseAPI.Data;
using StudentCourseAPI.Models;
using StudentCourseAPI.Models.Entities;

namespace StudentCourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentCourseController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public StudentCourseController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet("Students")]
        public async Task<ActionResult<List<SearchStudentDto>>> GetStudents(int page=1,int pageSize=5)
        {
            var totalCount=await dbContext.Students.CountAsync();
            var totalPages=(int)Math.Ceiling((decimal)totalCount/pageSize);
           
            List<SearchStudentDto> students=await dbContext.Students.Include(s => s.StudentCourses).ThenInclude(sc => sc.Course).Select(s => new SearchStudentDto()
            {
                Name= s.Name,
                Id=s.Id,
                Courses=s.StudentCourses.Select(sc=>sc.Course.courseName).ToList()
                

            }).Skip((page - 1) * pageSize)
              .Take(pageSize)
              .ToListAsync();

            return Ok(students);
        }

        [HttpGet("Student/{id}")]
        public ActionResult<SearchStudentDto> GetStudent(int id)
        {
            Students student = dbContext.Students.Include(s => s.StudentCourses).ThenInclude(sc => sc.Course).FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();


            SearchStudentDto result = new()
            {
                Id = student.Id,
                Name = student.Name,
                Courses = student.StudentCourses.Select(sc => sc.Course.courseName).ToList()
            };
    

            return Ok(result);
        }


        [HttpGet("Courses")]
        public async Task<ActionResult<List<SearchCoursesDto>>> GetCourses(int page,int pageSize)
        {
            int totalCount=await dbContext.Courses.CountAsync();
            var totalpages = (int)Math.Ceiling((decimal)totalCount / pageSize);
            
            List<SearchCoursesDto> courses = await dbContext.Courses.Include(s => s.StudentCourses).ThenInclude(sc => sc.Student).Select(s => new SearchCoursesDto()
            {
                Id = s.Id,
                courseName = s.courseName,
                courseCode = s.courseCode,
                Students = s.StudentCourses.Select(sc => sc.Student.Name).ToList()

            }).Skip((page - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();

            return Ok(courses);
        }

        [HttpGet("Course/{id}")]
        public ActionResult<SearchCoursesDto> GetCourse(int id)
        {
            Courses course = dbContext.Courses.Include(s => s.StudentCourses).ThenInclude(sc => sc.Student).FirstOrDefault(s => s.Id == id);

            if (course == null)
                return NotFound();

            SearchCoursesDto result = new()
            {
                Id = course.Id,
                courseName = course.courseName,
                courseCode= course.courseCode,
                Students = course.StudentCourses.Select(sc => sc.Student.Name).ToList()
            };

            return Ok(result);
        }

        [HttpPost("AddStudent")]
        public IActionResult AddStudent(AddStudentDto addStudentdto)
        {
            var student = new Students
            {
                Name = addStudentdto.Name,
                Level = addStudentdto.Level
            };
            dbContext.Students.Add(student);
            dbContext.SaveChanges();
            return Ok(student);
        }

        [HttpPost("AddCourse")]
        public IActionResult AddCourse(AddCourseDto addCoursedto)
        {
            var course = new Courses
            {
                courseName=addCoursedto.courseName,
                courseCode=addCoursedto.courseCode 
            };
            dbContext.Courses.Add(course);
            dbContext.SaveChanges();
            return Ok(course);
        }

        [HttpPost("enroll")]
        public IActionResult EnrollStudent(EnrollStudentsDto enrollStudentsDto)
        {
            foreach (var courseId in enrollStudentsDto.CourseIds)
            {
                bool exists = dbContext.StudentCourseMapping.Any(sc =>
                    sc.StudentId == enrollStudentsDto.StudentId &&
                    sc.CourseId == courseId);

                if (!exists)
                {
                    dbContext.StudentCourseMapping.Add(new StudentCourseMapping
                    {
                        StudentId = enrollStudentsDto.StudentId,
                        CourseId = courseId,
                        EnrolledAt = DateTime.UtcNow
                    });
                }
            }
            dbContext.SaveChanges();
            return Ok("Enrollment successful");
        }


        [HttpDelete("DeleteStudent/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = dbContext.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            dbContext.Students.Remove(student);
            dbContext.Students.Remove(student);
            dbContext.SaveChanges();
            return Ok("Student removed");
        }


        [HttpDelete("DeleteCourse/{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var course= dbContext.Courses.Find(id);
            if (course == null)
            {
                return NotFound();
            }
            dbContext.Courses.Remove(course);
            dbContext.SaveChanges();
            return Ok("Course removed");

        }





    }
}
