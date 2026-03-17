using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Mvc.Entities
{
    public class Student
    {
        public int Id { get; set; }

        [StringLength(50), Required]
        public string Name { get; set; } = null! ;
        public int Age { get; set; }
        public int DepartmentId { get; set; }
        [ValidateNever]
        public  Department Department { get; set; } = null!;
        [ValidateNever]
        public List<Course> Courses { get; set; } = new List<Course>();
        [ValidateNever]
        public List<StudentCourse> StudentCourses { get; set; } = [];



    }
}
