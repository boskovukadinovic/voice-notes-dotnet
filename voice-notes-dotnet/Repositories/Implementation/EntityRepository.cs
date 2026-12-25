using Microsoft.EntityFrameworkCore;
using voice_notes_dotnet.Data;
using voice_notes_dotnet.Entities;

namespace voice_notes_dotnet.Repositories;

public abstract class EntityRepository<TEntity> : IEntityRepository<TEntity>
    where TEntity : SystemInfo
{
    protected VoiceNotesDbContext DbContext { get; }

    protected EntityRepository(VoiceNotesDbContext dbContext)
    {
        DbContext = dbContext;
    }

    protected abstract DbSet<TEntity> Set { get; }

    public IQueryable<TEntity> Query(bool tracking = true)
    {
        return tracking ? Set : Set.AsNoTracking();
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await Set.AddAsync(entity, cancellationToken);
    }

    public Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        return Set.FirstOrDefaultAsync(entity => EF.Property<long>(entity, "Id") == id, cancellationToken);
    }
}
