namespace BooksApi.Exceptions;

public sealed class InvalidBookException(string message) : Exception(message);
