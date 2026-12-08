using Hms.Tests.Helpers;
using Hms.Web.Models;
using Hms.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hms.Tests.Baseline;

/// <summary>Smoke tests for the shared Day-0 schema (owned jointly).</summary>
public class SchemaTests
{
    [Fact]
    public void Notice_RecallNumber_MustBeUnique()
    {
        using var db = new TestDb();
        db.Context.Notices.Add(new Notice { RecallNumber = "Z-0001-2020", RecallClass = RecallClass.ClassII });
        db.Context.SaveChanges();

        db.Context.Notices.Add(new Notice { RecallNumber = "Z-0001-2020", RecallClass = RecallClass.ClassI });

        Assert.Throws<DbUpdateException>(() => db.Context.SaveChanges());
    }

    [Fact]
    public void DeletingReview_RemovesItsReviewNotices()
    {
        using var db = new TestDb();
        var user = new ApplicationUser { Id = "u1", UserName = "u1@test", DisplayName = "U1" };
        var notice = new Notice { RecallNumber = "Z-0002-2020" };
        var review = new RiskReview { Title = "R", CreatedById = "u1" };
        review.ReviewNotices.Add(new ReviewNotice { Notice = notice });
        db.Context.Users.Add(user);
        db.Context.RiskReviews.Add(review);
        db.Context.SaveChanges();

        db.Context.RiskReviews.Remove(review);
        db.Context.SaveChanges();

        Assert.Empty(db.Context.ReviewNotices);
        Assert.Single(db.Context.Notices);
    }
}
