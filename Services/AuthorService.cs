using System;
using System.Threading.Tasks;
using BookCatalogService.DTOs;
using BookCatalogService.Repositories;

namespace BookCatalogService.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repo;

        public AuthorService(IAuthorRepository repo)
        {
            _repo = repo;
        }

        public async Task<AuthorDto> CreateAuthorAsync(CreateAuthorDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Author name is required");

            var author = new Author
            {
                Name = dto.Name
            };

            author = await _repo.AddAsync(author);

            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name
            };
        }

        //get all authors
        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            var authors = await _repo.GetAllAsync();
            var result = new List<AuthorDto>();

            foreach (var a in authors)
            {
                result.Add(new AuthorDto
                {
                    Id = a.Id,
                    Name = a.Name
                });
            }

            return result;
        }

        // get author by id (or null)
        public async Task<AuthorDto?> GetByIdAsync(int id)
        {
            var author = await _repo.GetByIdAsync(id);
            if (author == null) return null;

            return new AuthorDto
            {
                Id = author.Id,
                Name = author.Name
            };
        }

    }
}
