using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Persistence.Configurations;

/// <summary>
/// Cấu hình cơ sở dùng chung cho các thực thể kế thừa BaseEntity (khóa chính tự tăng, cột isActived mặc định 1 và chỉ mục).
/// </summary>
public abstract class BaseEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : BaseEntity
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.IsActived)
            .HasColumnName("isActived")
            .IsRequired()
            .HasDefaultValue(BaseEntity.ActiveStatus);

        builder.HasIndex(x => x.IsActived);
    }
}
