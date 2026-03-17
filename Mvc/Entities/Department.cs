namespace Mvc.Entities
{
    public class Department
    {
        public int Id { get; set; }

        [MaxLength(20), Required]
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }

        public ICollection<Student> Students { get; set; } = new HashSet<Student>();

        public ICollection<Course> Courses { get; set; } = [];


    }
}
