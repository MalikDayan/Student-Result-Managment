using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;

namespace StudentApp.Controllers
{
    public class StudentController : Controller
    {
        // Simulating a data store with a list
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "John Doe", Age = 20, Course = "Mathematics" },
            new Student { Id = 2, Name = "Jane Smith", Age = 22, Course = "Physics" }
        };

        // Display all students
        public IActionResult Index()
        {
            return View(students);
        }

        // Show details of a student
        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            return View(student);  // Ye Details.cshtml ko render karega
        }

        // Add a new student
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            students.Add(student);
            return RedirectToAction("Index");
        }

        // Edit an existing student
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(int id, Student student)
        {
            var existingStudent = students.FirstOrDefault(s => s.Id == id);
            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Age = student.Age;
                existingStudent.Course = student.Course;
            }
            return RedirectToAction("Index");
        }

        // This action handles GET request and shows the delete confirmation view
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            return View(student); // Pass the student data to the Delete view for confirmation
        }

        // This action handles the POST request after the user confirms deletion
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            students.Remove(student);  // Remove the student from the list
            return RedirectToAction("Index");  // After deleting, redirect to the Index page
        }
    }
}