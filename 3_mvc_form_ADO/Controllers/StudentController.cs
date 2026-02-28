using Microsoft.AspNetCore.Mvc;
using form.Models;
using form.Data;

namespace form.Controllers;

public class StudentController : Controller
{
    private readonly StudentDAL _studentDAL;

    public StudentController(IConfiguration configuration)
    {
        _studentDAL = new StudentDAL(configuration);
    }

    // GET: Student/Index
    public IActionResult Index()
    {
        var students = _studentDAL.GetAllStudents();
        return View(students);
    }

    // GET: Student/Create
    public IActionResult Create()
    {
        return View();      // View Location: /Views/{ControllerName}/{ActionName}.cshtml
    }

    // POST: Student/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student student)
    {
        if (ModelState.IsValid)
        {
            bool result = _studentDAL.AddStudent(student);
            if (result)
            {
                TempData["SuccessMessage"] = "Student added successfully!";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Error adding student.";
            }
        }
        // Passes: student object + ModelState (automatic)
        return View(student);
    }

    // GET: Student/Edit/5
    public IActionResult Edit(int id)
    {
        var student = _studentDAL.GetStudentById(id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    // POST: Student/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Student student)
    {
        if (ModelState.IsValid)
        {
            bool result = _studentDAL.UpdateStudent(student);
            if (result)
            {
                TempData["SuccessMessage"] = "Student updated successfully!";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Error updating student.";
            }
        }
        return View(student);
    }

    // GET: Student/Delete/5
    public IActionResult Delete(int id)
    {
        var student = _studentDAL.GetStudentById(id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }

    // POST: Student/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        bool result = _studentDAL.DeleteStudent(id);
        if (result)
        {
            TempData["SuccessMessage"] = "Student deleted successfully!";
        }
        else
        {
            TempData["ErrorMessage"] = "Error deleting student.";
        }
        return RedirectToAction("Index");
    }

    // GET: Student/Details/5
    public IActionResult Details(int id)
    {
        var student = _studentDAL.GetStudentById(id);
        if (student == null)
        {
            return NotFound();
        }
        return View(student);
    }
}
