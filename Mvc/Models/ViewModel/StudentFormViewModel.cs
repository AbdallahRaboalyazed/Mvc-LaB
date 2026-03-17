using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Mvc.Models.ViewModel
{
    public class StudentFormViewModel
    {
        public Student Student { get; set; }
        [ValidateNever]
        public List<Department> Departments { get; set; }
        
    }
}
