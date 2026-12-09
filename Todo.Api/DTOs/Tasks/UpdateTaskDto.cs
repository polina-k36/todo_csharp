using System.ComponentModel.DataAnnotations;
using Todo.Api.Enums;

namespace Todo.Api.DTOs.Tasks;

public class UpdateTaskDto
{
    [StringLength(150, MinimumLength = 1)]
    public string? Title { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }

    [EnumDataType(typeof(Enums.TaskStatus))]
    public Enums.TaskStatus? Status { get; set; }

    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; set; }

    public DateTime? DueDate { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }
}