using Microsoft.EntityFrameworkCore;
using StudentCourseAPI.Models.Entities;

namespace StudentCourseAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Courses> Courses { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<StudentCourseMapping> StudentCourseMapping { get; set; }
    }
}
