using System.ComponentModel.DataAnnotations;

namespace backend.Models.DTOs;

public class NoteRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Content { get; set; }
}
