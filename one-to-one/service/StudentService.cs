using Microsoft.EntityFrameworkCore;
using one_to_one.Data;
using one_to_one.Models;

namespace one_to_one.Service;

public class StudentService
{
    private readonly StudentManagementContext _context;

    public StudentService(StudentManagementContext context)
    {
        _context = context;
    }

    public List<Student> GetAllStudents()
    {
        return _context.Students
                    .Include(s => s.AssignedRoom)
                    .ToList();
    }

    public void AddStudent(Student student)
    {
        _context.Students.Add(student);
        _context.SaveChanges();
    }
}