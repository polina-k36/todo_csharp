using System.ComponentModel.DataAnnotations;

namespace Todo.Api.DTOs.Categories
{
    public class SaveCategoryDto
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Description { get; set; }
    }
}
