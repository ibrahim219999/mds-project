using Hms.Tests.Helpers;
using Hms.Web.Auth;
using Hms.Web.Data;
using Hms.Web.Models;
using Hms.Web.Models.Enums;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;

namespace Hms.Tests.Collab;

/// <summary>A clock tests can set, so timestamps and ordering are predictable.</summary>
public sealed class FixedTimeProvider : TimeProvider
{
    private DateTimeOffset _now;

    public FixedTimeProvider(DateTimeOffset now) => _now = now;

    public override DateTimeOffset GetUtcNow() => _now;

    public void Advance(TimeSpan by) => _now += by;
}

/// <summary>
/// One in-memory database seeded with two employees, two customers and the Collab services wired up with a fixed
/// clock. Each test creates its own fixture, so tests never share state.
/// </summary>
public sealed class CollabFixture : IDisposable
{
    public const string Employee = "emp-0001";
    public const string OtherEmployee = "emp-0002";
    public const string Customer1 = "cust-0001";
    public const string Customer2 = "cust-0002";

    private readonly TestDb _db = new();
    private int _noticeCounter;

    public CollabFixture()
    {
        Clock = new FixedTimeProvider(new DateTimeOffset(2026, 6, 1, 9, 0, 0, TimeSpan.Zero));
        SeedIdentity();
        Audit = new AuditService(Context, Clock);
        Access = new AccessPolicy(Context);
        Shares = new ShareService(Context, Audit, Clock, NullLogger<ShareService>.Instance);
        Comments = new CommentService(Context, Access, Audit, Clock, NullLogger<CommentService>.Instance);
        Portal = new PortalService(Context, Access, Audit);
        Feedback = new FeedbackService(Context);
        Reports = new ReportService(Context, new ReportPdfRenderer(), Audit, Clock);
    }

    public AppDbContext Context => _db.Context;
    public AppDbContext NewContext() => _db.NewContext();
    public FixedTimeProvider Clock { get; }
    public AuditService Audit { get; }
    public AccessPolicy Access { get; }
    public ShareService Shares { get; }
    public CommentService Comments { get; }
    public PortalService Portal { get; }
    public FeedbackService Feedback { get; }
    public ReportService Reports { get; }

    /// <summary>Creates a review owned by <paramref name="ownerId"/> with the given number of notices attached.</summary>
    public RiskReview AddReview(string title = "Review", string ownerId = Employee, ReviewStatus status = ReviewStatus.Draft, int notices = 0)
    {
        var review = new RiskReview { Title = title, DeviceUnderReview = "Pump", Findings = "Findings text", Status = status, CreatedById = ownerId };
        for (var i = 0; i < notices; i++)
        {
            review.ReviewNotices.Add(new ReviewNotice { Notice = NewNotice(), Relevance = RelevanceRating.NotRated });
        }

        Context.RiskReviews.Add(review);
        Context.SaveChanges();
        return review;
    }

    public Notice NewNotice()
    {
        _noticeCounter++;
        return new Notice
        {
            RecallNumber = "T-" + _noticeCounter.ToString("0000"),
            TradeName = "Trade " + _noticeCounter,
            FirmName = "Firm",
            RecallClass = RecallClass.ClassII,
            RecallReason = "Reason"
        };
    }

    public void Dispose() => _db.Dispose();

    private void SeedIdentity()
    {
        var employeeRole = new IdentityRole { Id = "role-emp", Name = Roles.Employee, NormalizedName = "EMPLOYEE" };
        var customerRole = new IdentityRole { Id = "role-cust", Name = Roles.Customer, NormalizedName = "CUSTOMER" };
        Context.Roles.AddRange(employeeRole, customerRole);

        AddUser(Employee, "Erin Employee", "ANDtr", employeeRole.Id);
        AddUser(OtherEmployee, "Other Employee", "ANDtr", employeeRole.Id);
        AddUser(Customer1, "Chris Customer", "Acme", customerRole.Id);
        AddUser(Customer2, "Casey Customer", "ZenMed", customerRole.Id);
        Context.SaveChanges();
    }

    private void AddUser(string id, string name, string organisation, string roleId)
    {
        Context.Users.Add(new ApplicationUser { Id = id, UserName = id + "@test", Email = id + "@test", DisplayName = name, Organisation = organisation });
        Context.UserRoles.Add(new IdentityUserRole<string> { UserId = id, RoleId = roleId });
    }
}
