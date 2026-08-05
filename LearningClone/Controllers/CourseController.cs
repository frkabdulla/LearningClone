using LearningClone.Data;
using Microsoft.AspNetCore.Mvc;

namespace LearningClone.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            var courses = DummyData.GetCourses();
            return View(courses);
        }

        public IActionResult Details(int id)
        {
            var course = DummyData.GetCourses()
                                  .FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound();

            return View(course);
        }
    }
}
