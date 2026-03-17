namespace Mvc.Controllers
{
    public class CourseController : Controller
    {
        private readonly IEntityRepo<Course> _course;

        public CourseController(IEntityRepo<Course> course)
        {
            _course = course;
        }

        public IActionResult Index()
        {
            var courses = _course.GetAll();
            return View(courses);
        }

        public IActionResult Details(int id)
        {
            var course = _course.GetById(id);
            if (course is null) return NotFound();
            return View(course);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Course course)
        {
            if (!ModelState.IsValid)
                return View(course);

            _course.Add(course);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var course = _course.GetById(id);
            if (course is null) return NotFound();
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Course course)
        {
            if (!ModelState.IsValid)
                return View(course);

            _course.Update(course);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var course = _course.GetById(id);
            if (course is null) return NotFound();
            return View(course);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _course.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
