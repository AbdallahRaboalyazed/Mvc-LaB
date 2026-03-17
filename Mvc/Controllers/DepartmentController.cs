namespace Mvc.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IEntityRepo<Department> _dept;

        public DepartmentController(IEntityRepo<Department> dept)
        {
            _dept = dept;
        }

        public IActionResult Index()
        {
            var departments = _dept.GetAll();
            return View(departments);
        }

        public IActionResult Details(int id)
        {
            var dept = _dept.GetById(id);
            if (dept is null) return NotFound();
            return View(dept);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _dept.Add(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dept = _dept.GetById(id);
            if (dept is null) return NotFound();
            return View(dept);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            _dept.Update(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var dept = _dept.GetById(id);
            if (dept is null) return NotFound();
            return View(dept);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _dept.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
