using voice_notes_dotnet.Entities.Enums;

namespace voice_notes_dotnet.Dtos;

public class RecordingQueryParams : QueryParams
{
    public string? Title { get; set; }
    public RecordingStatus? Status { get; set; }
}
