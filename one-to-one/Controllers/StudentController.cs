using Microsoft.AspNetCore.Mvc;
using one_to_one.Models;
using one_to_one.Service;

namespace one_to_one.Controllers;

public class StudentController : Controller
{
    private readonly StudentService _service;

    public StudentController(StudentService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        return View(_service.GetAllStudents());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Student student, string roomNumber)
    {
        student.AssignedRoom = new HostelRoom
        {
            RoomNo = roomNumber
        };

        _service.AddStudent(student);

        return RedirectToAction("Index");
    }
}