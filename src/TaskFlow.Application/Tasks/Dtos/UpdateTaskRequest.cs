using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.Tasks.Dtos;

public class UpdateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }

    [Required]
    public string Status { get; set; } = "ToDo";

    public DateTime? DueDate { get; set; }

    public Guid? AssigneeId { get; set; }
}
