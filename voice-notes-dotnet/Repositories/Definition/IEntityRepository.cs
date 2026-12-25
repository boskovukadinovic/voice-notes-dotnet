using voice_notes_dotnet.Entities;

namespace voice_notes_dotnet.Repositories;

public interface IEntityRepository<TEntity>
    where TEntity : SystemInfo
{
    IQueryable<TEntity> Query(bool tracking = true);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken);
    Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken);
}
