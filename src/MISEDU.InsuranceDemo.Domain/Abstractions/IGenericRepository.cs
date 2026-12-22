using System.Linq.Expressions;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Domain.Abstractions;

/// <summary>
/// Giao diện Repository tổng quát cho các thực thể kế thừa BaseEntity (khóa chính int, IsActived 1/2).
/// </summary>
public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object?>>[] includes);

    Task<IReadOnlyList<T>> GetAllAsync(
        Expression<Func<T, bool>>? predicate = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> GetListAsync(
        Expression<Func<T, bool>>? predicate = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default,
        params Expression<Func<T, object?>>[] includes);

    IQueryable<T> GetQueryable(bool includeInactive = false);

    Task<bool> AnyAsync(
        Expression<Func<T, bool>> predicate,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    void Update(T entity);

    void SoftDelete(T entity, int? deletedBy = null);

    void Remove(T entity);
}
