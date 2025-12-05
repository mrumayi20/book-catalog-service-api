using System.ComponentModel.DataAnnotations;

namespace BookCatalogService.DTOs
{
    public class CreateCategoryDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

    }
}