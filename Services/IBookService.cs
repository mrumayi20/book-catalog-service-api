using System.Collections.Generic;
using System.Threading.Tasks;
using BookCatalogService.DTOs;

namespace BookCatalogService.Services
{
    public interface IBookService
    {
        Task<BookDto> CreateBookAsync(CreateBookDto dto);
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<bool> UpdateBookAsync(int id, UpdateBookDto dto);
        // Task<BookDto?> GetByIdAsync(int id);
        // Task<bool> DeleteAsync(int id);
    }
}
