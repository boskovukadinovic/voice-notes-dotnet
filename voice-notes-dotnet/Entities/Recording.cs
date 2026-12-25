using voice_notes_dotnet.Entities.Enums;

namespace voice_notes_dotnet.Entities;

public class Recording : SystemInfo
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? OriginalFilename { get; set; }
    public string? StoredPath { get; set; }
    public string? ContentType { get; set; }
    public RecordingStatus Status { get; set; }

    public static Recording Create(string title, string actor, DateTimeOffset now)
    {
        var recording = new Recording
        {
            Title = title,
            Status = RecordingStatus.Created
        };
        recording.MarkCreated(actor, now);
        return recording;
    }

    public void Rename(string title, string actor, DateTimeOffset now)
    {
        Title = title;
        MarkUpdated(actor, now);
    }
}
