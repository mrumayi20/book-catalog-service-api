using System.Threading.Tasks;

namespace BookCatalogService.Repositories
{
    public interface IAuthorRepository
    {
        Task<Author> AddAsync(Author author);
        Task<IEnumerable<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(int id);
    }
}
