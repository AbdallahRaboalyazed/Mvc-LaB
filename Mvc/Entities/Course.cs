namespace Mvc.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string? Name { get; set; } 
        public int Duration { get; set; }
        public List<Student> Students { get; set; } = [];
        public List<Department> Departments { get; set; } = [];

        public List<StudentCourse> StudentsCourse { get; set;} = [];
    }
}
