using voice_notes_dotnet.Dtos;

namespace voice_notes_dotnet.Services;

public interface IRecordingService
    : IEntityCrudService<RecordingQueryParams, RecordingResponse, RecordingInsertRequest, RecordingUpdateRequest>
{
}
