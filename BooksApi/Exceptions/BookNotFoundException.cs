namespace BooksApi.Exceptions;

public sealed class BookNotFoundException(string message) : Exception(message);
