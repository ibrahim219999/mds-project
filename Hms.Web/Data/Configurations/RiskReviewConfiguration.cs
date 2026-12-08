using Hms.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hms.Web.Data.Configurations;

public class RiskReviewConfiguration : IEntityTypeConfiguration<RiskReview>
{
    public void Configure(EntityTypeBuilder<RiskReview> b)
    {
        b.HasKey(r => r.Id);
        b.Property(r => r.Title).IsRequired().HasMaxLength(200);
        b.Property(r => r.DeviceUnderReview).HasMaxLength(200);
        b.Property(r => r.Description).HasMaxLength(4000);
        b.Property(r => r.Findings).HasMaxLength(8000);
        b.Property(r => r.CreatedById).IsRequired();
        b.HasOne(r => r.CreatedBy).WithMany().HasForeignKey(r => r.CreatedById).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(r => r.CreatedById);
    }
}
