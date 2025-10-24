using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.Comments.Dtos;

public class CreateCommentRequest
{
    [Required]
    [MaxLength(2000)]
    public string Body { get; set; } = string.Empty;
}
