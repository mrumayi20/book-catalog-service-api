using BookCatalogService.DTOs;

namespace BookCatalogService.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;

        public BookService(IBookRepository repo)
        {
            _repo = repo;
        }

        //add book in service layer
        public async Task<BookDto> CreateBookAsync(CreateBookDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new Exception("Title is required");

            var book = new Book
            {
                Title = dto.Title,
                AuthorId = dto.AuthorId,
                CategoryId = dto.CategoryId
            };

            await _repo.AddAsync(book);

            // Manual mapping instead of mapper.Map<BookDto>(book)
            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                AuthorName = book.Author?.Name ?? "",
                CategoryName = book.Category?.Name ?? ""
            };
        }
        //What does this code do? (service layer)
        //1.  Calls the repository to get all Book entities.
        //2. Converts each Book entity to a BookDto.
        //3. Returns a list of DTOs, which the controller wraps with Ok(...).

        //The service is where you would normally: Add validation, Apply rules 
        // (e.g., filtering, checking business constraints)
        //Coordinate between multiple repositories, etc.

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _repo.GetAllAsync();

            var result = new List<BookDto>();
            foreach (var b in books)
            {
                result.Add(new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    AuthorName = b.Author?.Name ?? "",
                    CategoryName = b.Category?.Name ?? ""
                });
            }

            return result;
        }

        public async Task<bool> UpdateBookAsync(int id, UpdateBookDto dto)
        {
            // 1. Load existing book from DB
            var book = await _repo.GetByIdAsync(id);
            if (book == null)
            {
                return false; // not found
            }

            // 2. Update fields
            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new Exception("Title is required");

            book.Title = dto.Title;
            book.AuthorId = dto.AuthorId;
            book.CategoryId = dto.CategoryId;

            // 3. Save changes
            await _repo.UpdateAsync(book);
            return true;
        }

    }

}
