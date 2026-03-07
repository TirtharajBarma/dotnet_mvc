using Microsoft.AspNetCore.Mvc;
using SimpleEFServices.Service;

public class CalculatorController : Controller
{
    private readonly CalculatorService _calculator;

    public CalculatorController(CalculatorService calculator)
    {
        _calculator = calculator;
    }

    public IActionResult Add()
    {
        int res = _calculator.Add(5, 3);
        return Content("Result = " + res);
    }
}