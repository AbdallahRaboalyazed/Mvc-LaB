using Microsoft.EntityFrameworkCore;
using Mvc.Entities;

namespace Mvc.Repo
{
    public class CourseRepo : IEntityRepo<Course>
    {
        private readonly AddDbContext _context;

        public CourseRepo(AddDbContext context)
        {
            _context = context;
        }

        public void Add(Course entity)
        {
            _context.Courses.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var course = GetById(id);
            if (course is null) return;
            _context.Courses.Remove(course);
            _context.SaveChanges();
        }

        public List<Course> GetAll()
        {
            return _context.Courses
                .Include(c => c.StudentsCourse)
                    .ThenInclude(sc => sc.Student)
                .ToList();
        }

        public Course? GetById(int id)
        {
            return _context.Courses
                .Include(c => c.StudentsCourse)
                    .ThenInclude(sc => sc.Student)
                .FirstOrDefault(c => c.Id == id);
        }

        public void Update(Course entity)
        {
            _context.Courses.Update(entity);
            _context.SaveChanges();
        }
    }
}