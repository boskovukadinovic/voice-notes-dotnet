namespace voice_notes_dotnet.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly VoiceNotesDbContext _dbContext;

    public UnitOfWork(VoiceNotesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
