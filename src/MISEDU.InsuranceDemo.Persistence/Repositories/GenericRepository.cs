using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Persistence.Repositories;

/// <summary>
/// Triển khai Generic Repository sử dụng EF Core, hỗ trợ nạp quan hệ (Includes) và lọc trạng thái xóa mềm (isActived = 1/2).
/// </summary>
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> DbSet;

    public GenericRepository(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object?>>[] includes)
    {
        IQueryable<T> query = DbSet.AsQueryable();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.FirstOrDefaultAsync(
            entity => entity.Id == id && entity.IsActived == BaseEntity.ActiveStatus,
            cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(
        Expression<Func<T, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
    {
        return await GetListAsync(predicate, includeInactive: false, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetListAsync(
        Expression<Func<T, bool>>? predicate = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object?>>[] includes)
    {
        IQueryable<T> query = DbSet.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(entity => entity.IsActived == BaseEntity.ActiveStatus);
        }

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public IQueryable<T> GetQueryable(bool includeInactive = false)
    {
        IQueryable<T> query = DbSet.AsQueryable();
        return includeInactive
            ? query
            : query.Where(entity => entity.IsActived == BaseEntity.ActiveStatus);
    }

    public async Task<bool> AnyAsync(
        Expression<Func<T, bool>> predicate,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = DbSet.AsQueryable();
        if (!includeInactive)
        {
            query = query.Where(entity => entity.IsActived == BaseEntity.ActiveStatus);
        }

        return await query.AnyAsync(predicate, cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken);
    }

    public void Update(T entity)
    {
        if (entity is IAuditableEntity auditable)
        {
            auditable.UpdatedAt = AppDbContext.GetVietnamNow();
        }

        DbSet.Update(entity);
    }

    public void SoftDelete(T entity, int? deletedBy = null)
    {
        entity.IsActived = BaseEntity.SoftDeletedStatus;

        if (entity is IAuditableEntity auditable)
        {
            auditable.DeletedAt = AppDbContext.GetVietnamNow();
            if (deletedBy.HasValue)
            {
                auditable.DeletedBy = deletedBy.Value;
            }
        }

        DbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        DbSet.Remove(entity);
    }
}
