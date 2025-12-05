using Microsoft.AspNetCore.Mvc;
using BookCatalogService.DTOs;
using BookCatalogService.Services;

namespace BookCatalogService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _service;

        public AuthorsController(IAuthorService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuthor(CreateAuthorDto dto)
        {
            var result = await _service.CreateAuthorAsync(dto);
            return CreatedAtAction(null, result); // simple 201 with body
        }
        // GET /api/Authors
        [HttpGet]
        public async Task<IActionResult> GetAllAuthors()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        //GET /api/Authors/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
