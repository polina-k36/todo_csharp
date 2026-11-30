using System.ComponentModel.DataAnnotations;
using Todo.Api.Enums;

namespace Todo.Api.DTOs.Tasks;

public class CreateTaskDto
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    [RegularExpression(@".*\S.*",
        ErrorMessage = "Title cannot contain only whitespace")]
    public string Title { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }
    
    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; set; }

    public DateTime? DueDate { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }
}