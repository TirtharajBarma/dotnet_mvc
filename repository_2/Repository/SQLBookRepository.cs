using repository_2.Data;
using repository_2.Models;

namespace repository_2.Repository;

public class SqlBookRepository : IBookRepository
{
    private readonly AppDbContext context;

    public SqlBookRepository(AppDbContext db)
    {
        context = db;
    }

    public List<Book> GetAllBooks()
    {
        return context.Books.ToList();
    }

    public List<Book> GetBooksByMinPrice(float price)
    {
        return context.Books.Where(b => b.Price >= price).ToList();
    }

    public Book? GetBookByName(string name)
    {
        return context.Books.FirstOrDefault(b =>
            b.Name != null && b.Name.ToLower() == name.ToLower());
    }
}