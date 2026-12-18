using BooksApi.Exceptions;
using BooksApi.Models;
using BooksApi.Repositories;

namespace BooksApi.Services;

public sealed class BookService(IBookRepository repository) : IBookService
{
    private readonly IBookRepository _repository = repository;

    public IReadOnlyList<Book> GetAll() => _repository.FindAll();

    public Book Add(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title))
            throw new InvalidBookException("Book title must not be empty");

        if (string.IsNullOrWhiteSpace(book.Author))
            throw new InvalidBookException("Book author must not be empty");

        return _repository.Add(book);
    }

    public void Delete(int id)
    {
        if (!_repository.DeleteById(id))
            throw new BookNotFoundException($"Book with id {id} not found");
    }
}
