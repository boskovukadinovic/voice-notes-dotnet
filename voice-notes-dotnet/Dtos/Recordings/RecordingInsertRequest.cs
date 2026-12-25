using System.ComponentModel.DataAnnotations;

namespace voice_notes_dotnet.Dtos;

public class RecordingInsertRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
}
