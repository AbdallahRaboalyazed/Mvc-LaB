using Microsoft.AspNetCore.Authorization;

using Mvc.Models.ViewModel;

namespace Mvc.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StudentController : Controller
    {
        private readonly IEntityRepo<Student> _st;
        private readonly IEntityRepo<Department> _dept;

        public StudentController(IEntityRepo<Student> st, IEntityRepo<Department> dept)
        {
            _st = st;
            _dept = dept;
        }

        public IActionResult Index()
        {
            var students = _st.GetAll();
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var student = _st.GetById(id);
            if (student is null) return NotFound();
            return View(student);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new StudentFormViewModel
            {
                Student = new Student(),
                Departments = _dept.GetAll()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(StudentFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Departments = _dept.GetAll();
                return View(vm);
            }
            _st.Add(vm.Student);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _st.GetById(id);
            if (student is null) return NotFound();
            var vm = new StudentFormViewModel
            {
                Student = student,
                Departments = _dept.GetAll()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(StudentFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Departments = _dept.GetAll();
                return View(vm);
            }
            _st.Update(vm.Student);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = _st.GetById(id);
            if (student is null) return NotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _st.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}