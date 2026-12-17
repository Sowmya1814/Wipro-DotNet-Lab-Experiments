using Microsoft.AspNetCore.Mvc;
using Experiment03_MVCValidation.Models;

namespace Experiment03_MVCValidation.Controllers
{
    public class StudentController : Controller
    {
        // Default conventional routing
        public IActionResult Index()
        {
            return Content("Student Management System");
        }

        // GET: /student/register
        [HttpGet("student/register")]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /student/register
        [HttpPost("student/register")]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }

            TempData["SuccessMessage"] =
                "Student registered successfully!";

            return RedirectToAction(nameof(Success));
        }

        // GET: /student/success
        [HttpGet("student/success")]
        public IActionResult Success()
        {
            return View();
        }

        // Custom attribute routing with integer constraint
        [HttpGet("student/details/{id:int}")]
        public IActionResult Details(int id)
        {
            return Content($"Student ID: {id}");
        }

        // Custom conventional routing
        public IActionResult Department(int year, string dept)
        {
            return Content(
                $"Year: {year}, Department: {dept}");
        }

        // Custom attribute routing
        [HttpGet("students/attribute/{year:int}/{dept}")]
        public IActionResult DepartmentAttribute(
            int year, string dept)
        {
            return Content(
                $"Attribute Route - Year: {year}, Department: {dept}");
        }
    }
}