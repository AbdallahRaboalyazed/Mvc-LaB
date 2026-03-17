namespace Mvc.Repo
{
    public class DepartmentRepo : IEntityRepo<Department>
    {
        private readonly AddDbContext _context;

        public DepartmentRepo(AddDbContext context)
        {
            _context = context;
        }

        public void Add(Department entity)
        {
            _context.Departments.Add(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var dept = GetById(id);
            if (dept is null) return;

            _context.Departments.Remove(dept);
            _context.SaveChanges();
        }

        public List<Department> GetAll()
        {
            return _context.Departments
                .Include(d => d.Students)
                .ToList();
        }

        public Department? GetById(int id)
        {
            return _context.Departments.Include(d => d.Students).ThenInclude(s => s.Courses)
                .FirstOrDefault(d => d.Id == id);
        }

        public void Update(Department entity)
        {
            _context.Departments.Update(entity);
            _context.SaveChanges();
        }
    }
}