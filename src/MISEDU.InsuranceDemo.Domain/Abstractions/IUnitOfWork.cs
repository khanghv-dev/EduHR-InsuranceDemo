using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Domain.Abstractions;

/// <summary>
/// Giao diện quản lý giao dịch (Unit of Work) đồng bộ thay đổi xuống cơ sở dữ liệu.
/// Hỗ trợ đầy đủ Begin, Commit và Rollback Transaction cho các Command thay đổi dữ liệu.
/// </summary>
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IGenericRepository<T> Repository<T>() where T : BaseEntity;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
