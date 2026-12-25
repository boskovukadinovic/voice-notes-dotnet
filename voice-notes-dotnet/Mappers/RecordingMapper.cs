using voice_notes_dotnet.Dtos;
using voice_notes_dotnet.Entities;

namespace voice_notes_dotnet.Mappers;

public class RecordingMapper : IEntityMapper<Recording, RecordingResponse, RecordingInsertRequest, RecordingUpdateRequest>
{
    public Recording ToEntity(RecordingInsertRequest request, string actor, DateTimeOffset now)
    {
        return Recording.Create(request.Title.Trim(), actor, now);
    }

    public void ApplyUpdate(Recording recording, RecordingUpdateRequest request, string actor, DateTimeOffset now)
    {
        recording.Rename(request.Title.Trim(), actor, now);
    }

    public RecordingResponse ToResponse(Recording recording)
    {
        return new RecordingResponse
        {
            Id = recording.Id,
            Title = recording.Title,
            OriginalFilename = recording.OriginalFilename,
            StoredPath = recording.StoredPath,
            ContentType = recording.ContentType,
            Status = recording.Status.ToString(),
            CreatedAt = recording.CreatedAt,
            CreatedBy = recording.CreatedBy,
            UpdatedAt = recording.UpdatedAt,
            UpdatedBy = recording.UpdatedBy
        };
    }
}
