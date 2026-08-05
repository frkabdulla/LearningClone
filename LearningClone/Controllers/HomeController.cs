using LearningClone.Data;
using LearningClone.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace LearningClone.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var courses = DummyData.GetCourses();
            return View(courses);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
