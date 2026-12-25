namespace voice_notes_dotnet.Services;

public interface IEntityCrudService<TQueryParams, TResponse, TInsertRequest, TUpdateRequest>
{
    Task<TResponse> InsertAsync(TInsertRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<TResponse>> ListAsync(TQueryParams query, CancellationToken cancellationToken);
    Task<TResponse> GetAsync(long id, CancellationToken cancellationToken);
    Task<TResponse> UpdateAsync(long id, TUpdateRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(long id, CancellationToken cancellationToken);
}
