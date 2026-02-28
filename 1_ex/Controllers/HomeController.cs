using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ex_1.Models;

namespace ex_1.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Square(int? num)
    {
        if(num == null)
            return Content("Please provide a number");
        return View(num.Value);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
