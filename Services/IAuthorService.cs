using System.Threading.Tasks;
using BookCatalogService.DTOs;

namespace BookCatalogService.Services
{
    public interface IAuthorService
    {
        Task<AuthorDto> CreateAuthorAsync(CreateAuthorDto dto);
        Task<IEnumerable<AuthorDto>> GetAllAsync();
        Task<AuthorDto?> GetByIdAsync(int id);
    }
}
