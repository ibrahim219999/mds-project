using Hms.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hms.Web.Data.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> b)
    {
        b.HasKey(c => c.Id);
        b.Property(c => c.Text).IsRequired().HasMaxLength(2000);
        b.Property(c => c.AuthorRole).IsRequired().HasMaxLength(20);
        b.Property(c => c.AuthorId).IsRequired();
        b.HasOne(c => c.Review).WithMany(r => r.Comments).HasForeignKey(c => c.ReviewId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(c => c.Notice).WithMany().HasForeignKey(c => c.NoticeId).OnDelete(DeleteBehavior.SetNull);
        b.HasOne(c => c.Author).WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(c => c.ReviewId);
    }
}
