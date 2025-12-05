using System.ComponentModel.DataAnnotations;

namespace BookCatalogService.DTOs
{
    public class CreateAuthorDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

    }
}