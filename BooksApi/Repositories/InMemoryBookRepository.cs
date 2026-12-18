using BooksApi.Models;

namespace BooksApi.Repositories;

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books = [];

    private readonly Lock _sync = new();
    private int _lastId;

    public IReadOnlyList<Book> FindAll()
    {
        lock (_sync)
        {
            return _books.ToList();
        }
    }

    public Book Add(Book book)
    {
        lock (_sync)
        {
            var saved = book with { Id = ++_lastId };
            _books.Add(saved);
            return saved;
        }
    }

    public bool DeleteById(int id)
    {
        lock (_sync)
        {
            return _books.RemoveAll(b => b.Id == id) > 0;
        }
    }
}
