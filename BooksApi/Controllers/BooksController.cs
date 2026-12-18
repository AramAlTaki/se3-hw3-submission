using BooksApi.Models;
using BooksApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BooksApi.Controllers;

[ApiController]
[Route("api/books")]
[Produces("application/json")]
public class BooksController(IBookService service) : ControllerBase
{
    private readonly IBookService _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Book>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Book>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpPost]
    [ProducesResponseType(typeof(Book), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<Book> Add([FromBody] Book book)
    {
        var created = _service.Add(book);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        _service.Delete(id);
        return NoContent();
    }
}
