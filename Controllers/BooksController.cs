using BookCatalogService.DTOs;
using BookCatalogService.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;

    public BooksController(IBookService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> CreateBook(CreateBookDto dto)
    {
        var result = await _service.CreateBookAsync(dto);
        return CreatedAtAction(null, result); // simple 201 with body
    }

    // 👇 NEW: PUT /api/Books/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, UpdateBookDto dto)
    {
        var updated = await _service.UpdateBookAsync(id, dto);

        if (!updated)
            return NotFound();  // book with this id doesn't exist

        return NoContent();     // 204, standard for successful PUT with no body
    }
}
