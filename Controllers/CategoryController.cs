using Microsoft.AspNetCore.Mvc;
using BookCatalogService.DTOs;
using BookCatalogService.Services;

namespace BookCatalogService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto dto)
        {
            var result = await _service.CreateCategoryAsync(dto);
            return CreatedAtAction(null, result); // simple 201 with body
        }
        // GET /api/Categories
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        //GET /api/Categories/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
