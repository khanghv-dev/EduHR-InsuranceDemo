using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Persistence.Configurations;

/// <summary>
/// Cấu hình EF Core Fluent API cho bảng hrEmployeeHealthInsurance (đúng đủ 18 cột theo thứ tự thiết kế).
/// </summary>
public sealed class HrEmployeeHealthInsuranceConfiguration : BaseEntityConfiguration<HrEmployeeHealthInsurance>
{
    public override void Configure(EntityTypeBuilder<HrEmployeeHealthInsurance> builder)
    {
        base.Configure(builder);

        builder.ToTable("hrEmployeeHealthInsurance");

        builder.Property(x => x.Id)
            .HasColumnName("healthInsuranceID")
            .HasColumnOrder(1);

        builder.Property(x => x.EmployeeId)
            .HasColumnName("employeeID")
            .IsRequired()
            .HasColumnOrder(2);

        builder.Property(x => x.FromMonth)
            .HasColumnName("fromMonth")
            .IsRequired()
            .HasColumnOrder(3);

        builder.Property(x => x.ToMonth)
            .HasColumnName("toMonth")
            .HasColumnOrder(4);

        builder.Property(x => x.UnitName)
            .HasColumnName("unitName")
            .HasMaxLength(256)
            .IsRequired()
            .HasColumnOrder(5);

        builder.Property(x => x.SalaryValue)
            .HasColumnName("salaryValue")
            .HasColumnType("NUMERIC(18,4)")
            .HasPrecision(18, 4)
            .IsRequired()
            .HasColumnOrder(6);

        builder.Property(x => x.SalaryValueType)
            .HasColumnName("salaryValueType")
            .IsRequired()
            .HasColumnOrder(7);

        builder.Property(x => x.AllowanceValue)
            .HasColumnName("allowanceValue")
            .HasColumnType("NUMERIC(18,4)")
            .HasPrecision(18, 4)
            .HasColumnOrder(8);

        builder.Property(x => x.AllowanceValueType)
            .HasColumnName("allowanceValueType")
            .HasColumnOrder(9);

        builder.Property(x => x.EvidenceFileName)
            .HasColumnName("evidenceFileName")
            .HasMaxLength(256)
            .HasColumnOrder(10);

        builder.Property(x => x.EvidenceFilePath)
            .HasColumnName("evidenceFilePath")
            .HasMaxLength(512)
            .IsUnicode(false)
            .HasColumnOrder(11);

        builder.Property(x => x.IsActived)
            .HasColumnOrder(12);

        builder.Property(x => x.CreatedBy)
            .HasColumnName("createdBy")
            .IsRequired()
            .HasColumnOrder(13);

        builder.Property(x => x.CreatedAt)
            .HasColumnName("createdAt")
            .IsRequired()
            .HasColumnOrder(14);

        builder.Property(x => x.UpdatedBy)
            .HasColumnName("updatedBy")
            .HasColumnOrder(15);

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updatedAt")
            .HasColumnOrder(16);

        builder.Property(x => x.DeletedBy)
            .HasColumnName("deletedBy")
            .HasColumnOrder(17);

        builder.Property(x => x.DeletedAt)
            .HasColumnName("deletedAt")
            .HasColumnOrder(18);

        builder.HasIndex(x => x.EmployeeId);
        builder.HasIndex(x => new { x.EmployeeId, x.IsActived });

        builder.HasOne(x => x.Employee)
            .WithMany(e => e.HealthInsurances)
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
