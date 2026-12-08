using Hms.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hms.Web.Data.Configurations;

public class ReviewNoticeConfiguration : IEntityTypeConfiguration<ReviewNotice>
{
    public void Configure(EntityTypeBuilder<ReviewNotice> b)
    {
        b.HasKey(rn => new { rn.ReviewId, rn.NoticeId });
        b.Property(rn => rn.EmployeeComment).HasMaxLength(4000);
        b.HasOne(rn => rn.Review).WithMany(r => r.ReviewNotices).HasForeignKey(rn => rn.ReviewId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(rn => rn.Notice).WithMany(n => n.ReviewNotices).HasForeignKey(rn => rn.NoticeId).OnDelete(DeleteBehavior.Cascade);
    }
}
