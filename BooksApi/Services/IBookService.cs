using BooksApi.Models;

namespace BooksApi.Services;

public interface IBookService
{
    IReadOnlyList<Book> GetAll();
    Book Add(Book book);
    void Delete(int id);
}
