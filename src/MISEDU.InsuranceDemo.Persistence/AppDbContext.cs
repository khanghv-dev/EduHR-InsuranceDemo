using Microsoft.EntityFrameworkCore;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Persistence;

/// <summary>
/// DbContext trung tâm kết nối cơ sở dữ liệu SQL Server cho bản demo Quản lý Bảo hiểm (6 bảng dữ liệu).
/// </summary>
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<HrSalaryBenefitMethod> SalaryBenefitMethods => Set<HrSalaryBenefitMethod>();

    public DbSet<HrAcademicRank> AcademicRanks => Set<HrAcademicRank>();

    public DbSet<HrScientificTitle> ScientificTitles => Set<HrScientificTitle>();

    public DbSet<HrEmployee> Employees => Set<HrEmployee>();

    public DbSet<HrEmployeeSocialInsurance> EmployeeSocialInsurances => Set<HrEmployeeSocialInsurance>();

    public DbSet<HrEmployeeHealthInsurance> EmployeeHealthInsurances => Set<HrEmployeeHealthInsurance>();

    /// <summary>
    /// Lấy thời gian hiện tại theo múi giờ Việt Nam (UTC+7).
    /// </summary>
    public static DateTime GetVietnamNow() => VietnamTimeHelper.Now();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tự động áp dụng đủ 6 lớp IEntityTypeConfiguration<T> trong assembly Persistence
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var vnNow = GetVietnamNow();

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.Entity is not IAuditableEntity auditable)
            {
                continue;
            }

            switch (entry.State)
            {
                case EntityState.Added:
                    if (auditable.CreatedAt == default)
                    {
                        auditable.CreatedAt = vnNow;
                    }
                    break;

                case EntityState.Modified:
                    if (entry.Entity.IsActived == BaseEntity.SoftDeletedStatus)
                    {
                        auditable.DeletedAt ??= vnNow;
                    }
                    else
                    {
                        auditable.UpdatedAt ??= vnNow;
                    }
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
