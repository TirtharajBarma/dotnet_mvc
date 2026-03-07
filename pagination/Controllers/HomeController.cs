using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using pagination.Data;
using pagination.Models;

namespace pagination.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index(int page = 1, int pageSize = 5)
    {
        var totalRecords = _db.CollegeMaster.Count();
        var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

        var students = _db.CollegeMaster
            .OrderBy(s => s.id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.PageSize = pageSize;

        return View(students);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
