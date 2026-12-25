using Microsoft.EntityFrameworkCore;
using voice_notes_dotnet.Data;
using voice_notes_dotnet.Entities;

namespace voice_notes_dotnet.Repositories;

public class RecordingRepository : EntityRepository<Recording>, IRecordingRepository
{
    public RecordingRepository(VoiceNotesDbContext dbContext)
        : base(dbContext)
    {
    }

    protected override DbSet<Recording> Set => DbContext.Recordings;
}
