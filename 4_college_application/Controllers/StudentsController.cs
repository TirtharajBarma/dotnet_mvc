using Microsoft.AspNetCore.Mvc;
using form.Models;
using form.Data;
using _4_college_application.Helpers;

namespace MyApp.Namespace
{
    public class StudentsController : Controller
    {
        // GET: StudentsController
        private readonly StudentDAL _studentDAL;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public StudentsController(IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _studentDAL = new StudentDAL(configuration);
            _webHostEnvironment = webHostEnvironment;
        }
        public ActionResult Index()
        {
            var students = _studentDAL.GetAllStudents();
            return View(students);
        }
        public IActionResult Create()
        {
            return View();     
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // SavePhoto -> saves to Directory
                    // ↓
                    // returns student_123.jpg
                    // ↓
                    // student.Photo = "student_123.jpg"
                    if (student.PhotoFile != null)
                        student.Photo = SavePhoto(student.PhotoFile);

                    bool result = _studentDAL.AddStudent(student);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "Student added successfully!";
                        return RedirectToAction("Index");
                    }
                    TempData["ErrorMessage"] = "Error adding student.";
                }
                TempData["ErrorMessage"] = "Please fix validation errors.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }
            return View(student);
        }

        // GET: Student/Edit/5
        public IActionResult Edit(long id)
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
            try
            {
                if (ModelState.IsValid)
                {
                    // Update photo if new one uploaded
                    if (student.PhotoFile != null)
                    {
                        DeletePhoto(student.Photo);
                        student.Photo = SavePhoto(student.PhotoFile);
                    }
                    else
                    {
                        // Keep existing photo
                        student.Photo = _studentDAL.GetStudentById(student.Id)?.Photo;
                    }

                    bool result = _studentDAL.UpdateStudent(student);
                    if (result)
                    {
                        TempData["SuccessMessage"] = "Student updated successfully!";
                        return RedirectToAction("Index");
                    }
                    TempData["ErrorMessage"] = "Error updating student.";
                }
                TempData["ErrorMessage"] = "Please fix validation errors.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }
            return View(student);
        }

        // GET: Student/Delete/5
        public IActionResult Delete(long id)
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
        public IActionResult DeleteConfirmed(long id)
        {
            try
            {
                var student = _studentDAL.GetStudentById(id);
                bool result = _studentDAL.DeleteStudent(id);
                
                if (result)
                {
                    DeletePhoto(student?.Photo);
                    TempData["SuccessMessage"] = "Student deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Error deleting student.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }
            return RedirectToAction("Index");
        }
        public IActionResult Details(long id)
        {
            var student = _studentDAL.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        // GET: Students/DownloadPdf/5
        public IActionResult DownloadPdf(long id)
        {
            var student = _studentDAL.GetStudentById(id);
            if (student == null)
            {
                return NotFound();
            }

            // Get the full path to the photo file
            string? photoPath = null;
            if (!string.IsNullOrEmpty(student.Photo))
            {
                photoPath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "students", student.Photo);
            }

            // Generate PDF
            byte[] pdfBytes = PdfGenerator.GenerateStudentPdf(student, photoPath);

            // Return PDF as downloadable file
            string fileName = $"Student_{student.Name?.Replace(" ", "_")}_{student.Id}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        // /wwwroot/images/Student/
        private string SavePhoto(IFormFile photo)
        {
            string fileName = $"student_{DateTime.Now.Ticks}.jpg";
            string folder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "students");
            Directory.CreateDirectory(folder);      // creating folder if not exist
            
            string filePath = Path.Combine(folder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                photo.CopyTo(stream);
            }
            return fileName;
        }

        // Delete photo from disk
        private void DeletePhoto(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;
            
            string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", "students", fileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}

