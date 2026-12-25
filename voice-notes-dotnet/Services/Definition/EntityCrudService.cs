using Microsoft.EntityFrameworkCore;
using voice_notes_dotnet.Data;
using voice_notes_dotnet.Dtos;
using voice_notes_dotnet.Entities;
using voice_notes_dotnet.Helpers;
using voice_notes_dotnet.Mappers;
using voice_notes_dotnet.Repositories;

namespace voice_notes_dotnet.Services;

public abstract class EntityCrudService<TEntity, TQueryParams, TResponse, TInsertRequest, TUpdateRequest>
    : IEntityCrudService<TQueryParams, TResponse, TInsertRequest, TUpdateRequest>
    where TEntity : SystemInfo
    where TQueryParams : QueryParams
{
    private readonly IEntityRepository<TEntity> _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEntityMapper<TEntity, TResponse, TInsertRequest, TUpdateRequest> _mapper;

    protected EntityCrudService(
        IEntityRepository<TEntity> repository,
        IUnitOfWork unitOfWork,
        IEntityMapper<TEntity, TResponse, TInsertRequest, TUpdateRequest> mapper)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    protected virtual string CurrentActor => "system";

    public async Task<TResponse> InsertAsync(TInsertRequest request, CancellationToken cancellationToken)
    {
        await PreInsertAsync(request, cancellationToken);

        var entity = _mapper.ToEntity(request, CurrentActor, DateTimeOffset.UtcNow);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await PostInsertAsync(entity, cancellationToken);
        return _mapper.ToResponse(entity);
    }

    public async Task<IReadOnlyList<TResponse>> ListAsync(TQueryParams query, CancellationToken cancellationToken)
    {
        query = await PreSearchAsync(query, cancellationToken);

        var entitiesQuery = ApplyQuery(_repository.Query(tracking: false), query);
        entitiesQuery = ApplySort(entitiesQuery, query);

        var entities = await entitiesQuery.ToListAsync(cancellationToken);
        entities = await PostSearchAsync(entities, query, cancellationToken);

        var responses = entities.Select(_mapper.ToResponse).ToList();
        return await PostSearchModifyDtos(responses, query, cancellationToken);
    }

    public async Task<TResponse> GetAsync(long id, CancellationToken cancellationToken)
    {
        var entity = await GetRequiredAsync(id, cancellationToken);
        return _mapper.ToResponse(entity);
    }

    public async Task<TResponse> UpdateAsync(long id, TUpdateRequest request, CancellationToken cancellationToken)
    {
        var entity = await GetRequiredAsync(id, cancellationToken);
        await PreUpdateAsync(entity, request, cancellationToken);

        _mapper.ApplyUpdate(entity, request, CurrentActor, DateTimeOffset.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await PostUpdateAsync(entity, cancellationToken);
        return _mapper.ToResponse(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var entity = await GetRequiredAsync(id, cancellationToken);
        await PreDeleteAsync(entity, cancellationToken);

        entity.MarkDeleted(CurrentActor, DateTimeOffset.UtcNow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await PostDeleteAsync(entity, cancellationToken);
    }

    protected virtual IQueryable<TEntity> ApplyQuery(IQueryable<TEntity> query, TQueryParams queryParams)
    {
        return query;
    }

    protected virtual IQueryable<TEntity> ApplySort(IQueryable<TEntity> query, TQueryParams queryParams)
    {
        return SortingHelper.ApplySort(query, queryParams.SortBy, queryParams.SortDirection);
    }

    protected virtual Task PreInsertAsync(TInsertRequest request, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    protected virtual Task PostInsertAsync(TEntity entity, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    protected virtual Task PreUpdateAsync(TEntity entity, TUpdateRequest request, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    protected virtual Task PostUpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    protected virtual Task<TQueryParams> PreSearchAsync(TQueryParams query, CancellationToken cancellationToken)
    {
        return Task.FromResult(query);
    }

    protected virtual Task<List<TEntity>> PostSearchAsync(
        List<TEntity> entities,
        TQueryParams query,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(entities);
    }

    protected virtual Task<IReadOnlyList<TResponse>> PostSearchModifyDtos(
        IReadOnlyList<TResponse> responses,
        TQueryParams query,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(responses);
    }

    protected virtual Task PreDeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    protected virtual Task PostDeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    protected abstract Exception CreateNotFoundException(long id);

    private async Task<TEntity> GetRequiredAsync(long id, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw CreateNotFoundException(id);
        }

        return entity;
    }
}
