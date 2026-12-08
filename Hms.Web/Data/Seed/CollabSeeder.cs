using Hms.Web.Auth;
using Hms.Web.Models;
using Hms.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Hms.Web.Data.Seed;

/// <summary>
/// Member B's demo data (order 20). When the Notices table is empty it first inserts six fictional DEMO- notices,
/// otherwise it reuses the notices that are already imported. It then creates one shared demo review (shared with
/// customer1, with comments from both sides) and one private draft review, each only if its title is missing.
/// </summary>
public class CollabSeeder : IDataSeeder
{
    public const string SharedReviewTitle = "Demo: infusion pump shared review";
    public const string DraftReviewTitle = "Demo: private draft review";

    public int Order => 20;

    public async Task SeedAsync(AppDbContext db, IServiceProvider services)
    {
        var employeeId = DemoUsers.Employee.Id;
        var customerId = DemoUsers.Customer1.Id;
        if (!await db.Users.AnyAsync(u => u.Id == employeeId) || !await db.Users.AnyAsync(u => u.Id == customerId))
        {
            return;
        }

        if (!await db.Notices.AnyAsync())
        {
            db.Notices.AddRange(BuildDemoNotices());
            await db.SaveChangesAsync();
        }

        var notices = await db.Notices.OrderBy(n => n.Id).Take(4).ToListAsync();
        if (notices.Count < 3)
        {
            return;
        }

        if (!await db.RiskReviews.AnyAsync(r => r.Title == SharedReviewTitle))
        {
            await SeedSharedReviewAsync(db, notices, employeeId, customerId);
        }

        if (!await db.RiskReviews.AnyAsync(r => r.Title == DraftReviewTitle))
        {
            await SeedDraftReviewAsync(db, notices, employeeId);
        }
    }

    private static async Task SeedSharedReviewAsync(AppDbContext db, List<Notice> notices, string employeeId, string customerId)
    {
        var now = DateTime.UtcNow;
        var review = new RiskReview
        {
            Title = SharedReviewTitle,
            Description = "Recall activity relevant to the infusion pumps in our hospital customers' fleets.",
            DeviceUnderReview = "Volumetric infusion pump, model IP-200",
            Findings = "Two of the three notices affect pump software or tubing sets that Acme Hospital uses. "
                + "We recommend checking the installed software version and quarantining affected tubing lots.",
            Status = ReviewStatus.Shared,
            CreatedById = employeeId,
            CreatedAt = now.AddDays(-3),
            UpdatedAt = now.AddDays(-2)
        };

        var ratings = new[] { RelevanceRating.High, RelevanceRating.Medium, RelevanceRating.Low };
        var remarks = new[]
        {
            "Directly affects the IP-200 software release you run. Update before the next clinical cycle.",
            "Only relevant if you stock the 20-drop tubing sets listed in the notice.",
            "Different product family; included for completeness."
        };
        for (var i = 0; i < 3; i++)
        {
            review.ReviewNotices.Add(new ReviewNotice
            {
                NoticeId = notices[i].Id,
                Relevance = ratings[i],
                EmployeeComment = remarks[i],
                AddedAt = now.AddDays(-3)
            });
        }

        review.Shares.Add(new Share { CustomerId = customerId, SharedById = employeeId, SharedAt = now.AddDays(-2) });
        db.RiskReviews.Add(review);
        await db.SaveChangesAsync();

        db.Comments.AddRange(
            new Comment
            {
                ReviewId = review.Id,
                NoticeId = notices[0].Id,
                AuthorId = customerId,
                AuthorRole = Roles.Customer,
                Text = "We run this software version on 12 pumps. Is a field service visit included?",
                CreatedAt = now.AddDays(-1).AddHours(-3),
                IsRead = true
            },
            new Comment
            {
                ReviewId = review.Id,
                NoticeId = notices[0].Id,
                AuthorId = employeeId,
                AuthorRole = Roles.Employee,
                Text = "Yes, the manufacturer covers the update. We will send you the contact details.",
                CreatedAt = now.AddDays(-1).AddHours(-2),
                IsRead = true
            },
            new Comment
            {
                ReviewId = review.Id,
                AuthorId = customerId,
                AuthorRole = Roles.Customer,
                Text = "Thank you. Please also let us know when the Class I notice is terminated.",
                CreatedAt = now.AddHours(-5),
                IsRead = false
            });
        db.AuditLogs.Add(new AuditLog
        {
            UserId = employeeId,
            Action = "ShareCreated",
            ReviewId = review.Id,
            Details = "Shared with " + DemoUsers.Customer1.Email,
            Timestamp = now.AddDays(-2)
        });
        await db.SaveChangesAsync();
    }

    private static async Task SeedDraftReviewAsync(AppDbContext db, List<Notice> notices, string employeeId)
    {
        var now = DateTime.UtcNow;
        var review = new RiskReview
        {
            Title = DraftReviewTitle,
            Description = "Internal working review that has not been shared with any customer.",
            DeviceUnderReview = "Patient monitor, model PM-50",
            Findings = "Work in progress. Not for customers.",
            Status = ReviewStatus.Draft,
            CreatedById = employeeId,
            CreatedAt = now.AddDays(-1),
            UpdatedAt = now.AddDays(-1)
        };
        review.ReviewNotices.Add(new ReviewNotice
        {
            NoticeId = notices[^1].Id,
            Relevance = RelevanceRating.Medium,
            EmployeeComment = "Check whether our monitors use this sensor.",
            AddedAt = now.AddDays(-1)
        });
        db.RiskReviews.Add(review);
        await db.SaveChangesAsync();
    }

    private static List<Notice> BuildDemoNotices()
    {
        Notice Make(string number, RecallClass recallClass, string code, string codeName, string regulation, string trade, string description, string firm, string reason, int daysAgo, bool terminated) =>
            new()
            {
                RecallNumber = number,
                RecallClass = recallClass,
                ProductCode = code,
                ProductCodeName = codeName,
                RegulationNumber = regulation,
                TradeName = trade,
                ProductDescription = description,
                FirmName = firm,
                FeiNumber = "9990" + number.Substring(5, 4),
                RecallReason = reason,
                ClassificationDate = DateTime.UtcNow.Date.AddDays(-daysAgo - 10),
                PostedDate = DateTime.UtcNow.Date.AddDays(-daysAgo),
                TerminationDate = terminated ? DateTime.UtcNow.Date.AddDays(-5) : null
            };

        return new List<Notice>
        {
            Make("DEMO-0001-2026", RecallClass.ClassI, "FRN", "Pump, infusion", "880.5725", "IP-200 Volumetric Infusion Pump",
                "IP-200 volumetric infusion pump, software versions 3.1 to 3.4, all serial numbers.", "Fictional Infusion Systems Ltd (DEMO)",
                "A software fault can stop the pump delivering fluid without raising an alarm.", 40, false),
            Make("DEMO-0002-2026", RecallClass.ClassII, "FPA", "Set, administration, intravascular", "880.5440", "IP Clear-Flow Tubing Set 20 drop",
                "Administration tubing set, 20 drops per millilitre, sterile, single use. Lots 24A-24F.", "Fictional Infusion Systems Ltd (DEMO)",
                "Some tubing sets may have a loose connector that can leak during infusion.", 32, false),
            Make("DEMO-0003-2026", RecallClass.ClassIII, "DQA", "Oximeter", "870.2700", "PulseCheck Fingertip Oximeter",
                "Fingertip pulse oximeter, model PC-10, blue case.", "Demo Respiratory Devices Inc (DEMO)",
                "The printed user manual shows an incorrect battery type.", 25, true),
            Make("DEMO-0004-2026", RecallClass.ClassII, "MHX", "Monitor, physiological, patient", "870.2300", "CareView PM-50 Patient Monitor",
                "Bedside patient monitor, model PM-50, with SpO2 sensor port.", "Example Monitoring Corp (DEMO)",
                "Sensor cable connectors may corrode, giving intermittent oxygen saturation readings.", 18, false),
            Make("DEMO-0005-2026", RecallClass.ClassI, "LDD", "Defibrillator, automatic external", "870.5310", "RescueAED Compact",
                "Automated external defibrillator, model RA-3, with pad cartridge.", "Sample Cardiac Devices Ltd (DEMO)",
                "Battery may fail a self-test and not deliver a shock when needed.", 12, false),
            Make("DEMO-0006-2026", RecallClass.ClassIII, "KGN", "Dressing, wound", "878.4018", "SoftSeal Wound Dressing",
                "Sterile foam wound dressing, 10 cm by 10 cm, box of 20.", "Placeholder Wound Care Co (DEMO)",
                "Outer carton labelling lists the wrong lot expiry date format.", 7, false)
        };
    }
}
