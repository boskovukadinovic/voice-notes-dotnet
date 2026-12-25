using voice_notes_dotnet.Data;
using voice_notes_dotnet.Dtos;
using voice_notes_dotnet.Entities;
using voice_notes_dotnet.Exceptions;
using voice_notes_dotnet.Mappers;
using voice_notes_dotnet.Repositories;

namespace voice_notes_dotnet.Services;

public class RecordingService
    : EntityCrudService<Recording, RecordingQueryParams, RecordingResponse, RecordingInsertRequest, RecordingUpdateRequest>,
      IRecordingService
{
    public RecordingService(
        IRecordingRepository recordingRepository,
        IUnitOfWork unitOfWork,
        RecordingMapper recordingMapper)
        : base(recordingRepository, unitOfWork, recordingMapper)
    {
    }

    protected override IQueryable<Recording> ApplyQuery(IQueryable<Recording> query, RecordingQueryParams queryParams)
    {
        if (!string.IsNullOrWhiteSpace(queryParams.Title))
        {
            var title = queryParams.Title.Trim();
            query = query.Where(recording => recording.Title.Contains(title));
        }

        if (queryParams.Status is not null)
        {
            query = query.Where(recording => recording.Status == queryParams.Status);
        }

        return query;
    }

    protected override Exception CreateNotFoundException(long id)
    {
        return new RecordingNotFoundException(id);
    }
}
