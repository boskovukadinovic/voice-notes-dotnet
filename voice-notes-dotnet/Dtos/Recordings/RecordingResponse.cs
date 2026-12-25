namespace voice_notes_dotnet.Dtos;

public class RecordingResponse
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? OriginalFilename { get; set; }
    public string? StoredPath { get; set; }
    public string? ContentType { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
