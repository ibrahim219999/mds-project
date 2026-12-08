using Hms.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hms.Web.Data.Configurations;

public class NoticeConfiguration : IEntityTypeConfiguration<Notice>
{
    public void Configure(EntityTypeBuilder<Notice> b)
    {
        b.HasKey(n => n.Id);
        b.Property(n => n.RecallNumber).IsRequired().HasMaxLength(40);
        b.HasIndex(n => n.RecallNumber).IsUnique();
        b.Property(n => n.ProductCode).HasMaxLength(20);
        b.HasIndex(n => n.ProductCode);
        b.Property(n => n.ProductCodeName).HasMaxLength(300);
        b.Property(n => n.RegulationNumber).HasMaxLength(40);
        b.Property(n => n.TradeName).HasMaxLength(500);
        b.Property(n => n.FeiNumber).HasMaxLength(40);
        b.Property(n => n.FirmName).HasMaxLength(300);
        b.HasIndex(n => n.FirmName);
        b.HasIndex(n => n.RecallClass);
        b.HasIndex(n => n.PostedDate);
    }
}
