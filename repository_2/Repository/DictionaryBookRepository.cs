using repository_2.Models;

namespace repository_2.Repository;

public class DictionaryBookRepository : IBookRepository
{
    private Dictionary<int, Book> books = new Dictionary<int, Book>()
    {
        { 1, new Book { Id = 1, Name = "C# in Depth",              AuthorName = "Jon Skeet",       Price = 800 } },
        { 2, new Book { Id = 2, Name = "Clean Code",               AuthorName = "Robert Martin",   Price = 600 } },
        { 3, new Book { Id = 3, Name = "Design Patterns",          AuthorName = "Gang of Four",    Price = 450 } },
        { 4, new Book { Id = 4, Name = "The Pragmatic Programmer", AuthorName = "David Thomas",    Price = 700 } },
        { 5, new Book { Id = 5, Name = "Head First C#",            AuthorName = "Andrew Stellman", Price = 300 } },
    };

    public List<Book> GetAllBooks()
    {
        return books.Values.ToList();
    }

    public List<Book> GetBooksByMinPrice(float price)
    {
        return books.Values.Where(b => b.Price >= price).ToList();
    }

    public Book? GetBookByName(string name)
    {
        return books.Values.FirstOrDefault(b =>
            b.Name != null && b.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}
