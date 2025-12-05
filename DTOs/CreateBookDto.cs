namespace BookCatalogService.DTOs
{
    public class CreateBookDto
    {
        public string Title { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }
    }
}
