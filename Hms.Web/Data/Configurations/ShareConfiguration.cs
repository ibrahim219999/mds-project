using Hms.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hms.Web.Data.Configurations;

public class ShareConfiguration : IEntityTypeConfiguration<Share>
{
    public void Configure(EntityTypeBuilder<Share> b)
    {
        b.HasKey(s => s.Id);
        b.Ignore(s => s.IsActive);
        b.Property(s => s.CustomerId).IsRequired();
        b.Property(s => s.SharedById).IsRequired();
        b.HasOne(s => s.Review).WithMany(r => r.Shares).HasForeignKey(s => s.ReviewId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(s => s.Customer).WithMany().HasForeignKey(s => s.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(s => s.SharedBy).WithMany().HasForeignKey(s => s.SharedById).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(s => new { s.ReviewId, s.CustomerId });
    }
}
