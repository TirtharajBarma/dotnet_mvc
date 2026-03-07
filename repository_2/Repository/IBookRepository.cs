using repository_2.Models;

namespace repository_2.Repository;

public interface IBookRepository
{
    List<Book> GetAllBooks();
    List<Book> GetBooksByMinPrice(float price);
    Book? GetBookByName(string name);
}
