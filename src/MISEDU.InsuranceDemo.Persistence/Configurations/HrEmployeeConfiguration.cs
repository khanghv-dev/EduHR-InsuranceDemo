using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Persistence.Configurations;

public sealed class HrEmployeeConfiguration : BaseEntityConfiguration<HrEmployee>
{
    public override void Configure(EntityTypeBuilder<HrEmployee> builder)
    {
        base.Configure(builder);

        builder.ToTable("hrEmployees");

        builder.Property(x => x.Id)
            .HasColumnName("employeeID")
            .HasColumnOrder(1);

        builder.Property(x => x.EmployeeCode)
            .HasColumnName("employeeCode")
            .HasMaxLength(32)
            .IsUnicode(false)
            .IsRequired()
            .HasColumnOrder(2);

        builder.Property(x => x.FullName)
            .HasColumnName("fullName")
            .HasMaxLength(128)
            .IsRequired()
            .HasColumnOrder(3);

        builder.Property(x => x.Gender)
            .HasColumnName("gender")
            .HasMaxLength(16)
            .IsRequired()
            .HasColumnOrder(4);

        builder.Property(x => x.DateOfBirth)
            .HasColumnName("dateOfBirth")
            .IsRequired()
            .HasColumnOrder(5);

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(128)
            .IsUnicode(false)
            .IsRequired()
            .HasColumnOrder(6);

        builder.Property(x => x.PhoneNumber)
            .HasColumnName("phoneNumber")
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired()
            .HasColumnOrder(7);

        builder.Property(x => x.DepartmentName)
            .HasColumnName("departmentName")
            .HasMaxLength(128)
            .IsRequired()
            .HasColumnOrder(8);

        builder.Property(x => x.PositionName)
            .HasColumnName("positionName")
            .HasMaxLength(128)
            .IsRequired()
            .HasColumnOrder(9);

        builder.Property(x => x.SalaryBenefitMethodId)
            .HasColumnName("salaryBenefitMethodID")
            .IsRequired()
            .HasColumnOrder(10);

        builder.Property(x => x.AcademicRankId)
            .HasColumnName("academicRankID")
            .IsRequired()
            .HasColumnOrder(11);

        builder.Property(x => x.ScientificTitleId)
            .HasColumnName("scientificTitleID")
            .IsRequired()
            .HasColumnOrder(12);

        builder.Property(x => x.IsActived)
            .HasColumnOrder(13);

        builder.HasIndex(x => x.EmployeeCode).IsUnique();

        builder.HasOne(x => x.SalaryBenefitMethod)
            .WithMany(m => m.Employees)
            .HasForeignKey(x => x.SalaryBenefitMethodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicRank)
            .WithMany(r => r.Employees)
            .HasForeignKey(x => x.AcademicRankId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ScientificTitle)
            .WithMany(t => t.Employees)
            .HasForeignKey(x => x.ScientificTitleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
