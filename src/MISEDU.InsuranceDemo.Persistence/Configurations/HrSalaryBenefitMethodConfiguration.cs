using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Persistence.Configurations;

public sealed class HrSalaryBenefitMethodConfiguration : BaseEntityConfiguration<HrSalaryBenefitMethod>
{
    public override void Configure(EntityTypeBuilder<HrSalaryBenefitMethod> builder)
    {
        base.Configure(builder);

        builder.ToTable("hrSalaryBenefitMethod");

        builder.Property(x => x.Id)
            .HasColumnName("salaryBenefitMethodID")
            .HasColumnOrder(1);

        builder.Property(x => x.Code)
            .HasColumnName("salaryBenefitMethodCode")
            .HasMaxLength(32)
            .IsUnicode(false)
            .IsRequired()
            .HasColumnOrder(2);

        builder.Property(x => x.Name)
            .HasColumnName("salaryBenefitMethodName")
            .HasMaxLength(128)
            .IsRequired()
            .HasColumnOrder(3);

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(256)
            .HasColumnOrder(4);

        builder.Property(x => x.IsActived)
            .HasColumnOrder(5);

        builder.HasIndex(x => x.Code).IsUnique();
    }
}
