namespace voice_notes_dotnet.Mappers;

public interface IEntityMapper<TEntity, TResponse, TInsertRequest, TUpdateRequest>
{
    TEntity ToEntity(TInsertRequest request, string actor, DateTimeOffset now);
    void ApplyUpdate(TEntity entity, TUpdateRequest request, string actor, DateTimeOffset now);
    TResponse ToResponse(TEntity entity);
}
