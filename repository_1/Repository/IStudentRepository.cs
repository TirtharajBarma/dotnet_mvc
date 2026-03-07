using repository.Models;

namespace repository.Repository;

public interface IStudentRepository
{
    List<Student> GetAllStudents();
    void AddStudent(Student student);
}