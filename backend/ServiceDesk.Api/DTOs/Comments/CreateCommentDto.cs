namespace ServiceDesk.Api.DTOs.Comments;

using System.ComponentModel.DataAnnotations;

public class CreateCommentDto
{
    [Required]
    [MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
}