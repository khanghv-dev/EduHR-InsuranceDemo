using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Persistence.Configurations;

public sealed class HrScientificTitleConfiguration : BaseEntityConfiguration<HrScientificTitle>
{
    public override void Configure(EntityTypeBuilder<HrScientificTitle> builder)
    {
        base.Configure(builder);

        builder.ToTable("hrScientificTitle");

        builder.Property(x => x.Id)
            .HasColumnName("scientificTitleID")
            .HasColumnOrder(1);

        builder.Property(x => x.Code)
            .HasColumnName("scientificTitleCode")
            .HasMaxLength(32)
            .IsUnicode(false)
            .IsRequired()
            .HasColumnOrder(2);

        builder.Property(x => x.Name)
            .HasColumnName("scientificTitleName")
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
