namespace BooksApi.Models;

public sealed record Book(
    int Id,
    string? Title,
    string? Author,
    string? Isbn,
    int? PublishedYear);
