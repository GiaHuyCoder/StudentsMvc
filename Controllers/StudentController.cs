using Microsoft.AspNetCore.Mvc;
using StudentsMvc.Models;
using StudentsMvc.Services;
namespace StudentsMvc.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> _students = FakeStudentGenerator.Generate(100000);

        public IActionResult Index(int page = 1 , int pageSize = 50)
        {
            int totalItems = _students.Count;
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var pagedStudents = _students 
                .Skip((page-1)*pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalItems = totalPages;
            ViewBag.TotalPages = totalPages;

            return View(pagedStudents);
        }
    }
}
