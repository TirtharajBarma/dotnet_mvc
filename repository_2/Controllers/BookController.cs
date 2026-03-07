using Microsoft.AspNetCore.Mvc;
using repository_2.Models;
using repository_2.Repository;

namespace repository_2.Controllers;

public class BookController : Controller
{
    private readonly IBookRepository repo;

    public BookController(IBookRepository repository)
    {
        repo = repository;
    }

    // GET /book/listall
    [HttpGet("book/listall")]
    public IActionResult ListAll()
    {
        var books = repo.GetAllBooks();
        var result = books.Select(b => $"[{b.Id}] {b.Name} by {b.AuthorName} - Rs.{b.Price}");
        return Content(string.Join("\n", result));
    }

    // GET /book/listbyprice?price=500
    [HttpGet("book/listbyprice")]
    public IActionResult ListByPrice(float price)
    {
        var books = repo.GetBooksByMinPrice(price);

        if (!books.Any())
            return Content($"No books found above Rs.{price}");

        var result = books.Select(b => $"[{b.Id}] {b.Name} by {b.AuthorName} - Rs.{b.Price}");
        return Content(string.Join("\n", result));
    }

    // GET /book/bookbyname?name=Clean Code
    [HttpGet("book/bookbyname")]
    public IActionResult BookByName(string name)
    {
        var book = repo.GetBookByName(name);

        if (book == null)
            return Content($"Book '{name}' not found");

        return Content($"[{book.Id}] {book.Name} by {book.AuthorName} - Rs.{book.Price}");
    }
}