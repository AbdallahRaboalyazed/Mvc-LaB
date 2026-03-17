namespace Mvc.Repo
{

    public class StudentRepo : IEntityRepo<Student>
    {
        private readonly AddDbContext _context;

        public StudentRepo(AddDbContext context)
        {
            _context = context;
        }
        public List<Student> GetAll()
        {
            return _context.Students
                .Include(s => s.Department)
                .Include(s => s.StudentCourses)
                 .ThenInclude(sc => sc.Course)
                .ToList();
        }
        public Student? GetById(int id)
        {
            return _context.Students
                .Include(s => s.Department)
                .FirstOrDefault(s => s.Id == id);
        }
        public void Add(Student student)
        {

            _context.Students.Add(student);
            _context.SaveChanges();
        }
        public void Update(Student student)
        {

            _context.Students.Update(student);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student is null) return;

            _context.Students.Remove(student);
            _context.SaveChanges();
        }
    }

}
