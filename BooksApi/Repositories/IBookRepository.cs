using BooksApi.Models;

namespace BooksApi.Repositories;

public interface IBookRepository
{
    IReadOnlyList<Book> FindAll();
    Book Add(Book book);
    bool DeleteById(int id);
}
