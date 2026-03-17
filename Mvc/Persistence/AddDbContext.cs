using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Mvc.Persistence
{
    public class AddDbContext : IdentityDbContext
    {
        private const string AdminRoleId = "a1b2c3d4-e5f6-7890-abcd-ef1234567890";
        private const string StudentRoleId = "b2c3d4e5-f6a7-8901-bcde-f12345678901";
        private const string InstructorRoleId = "c3d4e5f6-a7b8-9012-cdef-123456789012";
        public AddDbContext(DbContextOptions<AddDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<IdentityRole>(r =>
            {
                r.HasData(new IdentityRole { Id = AdminRoleId , Name = "Admin", NormalizedName = "ADMIN" });
                r.HasData(new IdentityRole { Id = StudentRoleId ,Name = "Student", NormalizedName = "STUDENT" });
                r.HasData(new IdentityRole { Id = InstructorRoleId , Name = "Instructor", NormalizedName = "INSTRUCTOR" });
            });


        }
    }
}
