using Hms.Web.Auth;
using Hms.Web.Models;
using Hms.Web.Services.Collab;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Hms.Tests.Collab;

public class UserAdminServiceTests : IDisposable
{
    private readonly CollabFixture _f = new();
    private readonly Mock<UserManager<ApplicationUser>> _users;

    public UserAdminServiceTests()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        _users = new Mock<UserManager<ApplicationUser>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    public void Dispose() => _f.Dispose();

    private UserAdminService Service() => new(_users.Object, _f.Context, _f.Audit, _f.Clock);

    [Fact]
    public async Task CreateCustomer_AssignsOnlyTheCustomerRole()
    {
        ApplicationUser? created = null;
        _users.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .Callback<ApplicationUser, string>((u, _) => created = u)
            .ReturnsAsync(IdentityResult.Success);
        _users.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);

        var result = await Service().CreateCustomerAsync(new NewCustomerRequest("  Pat  ", " Org ", " pat@org.test ", "Passw0rd!"), null);

        Assert.True(result.Succeeded);
        _users.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Customer), Times.Once);
        _users.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), Roles.Employee), Times.Never);
        Assert.Equal("Pat", created!.DisplayName);
        Assert.Equal("Org", created.Organisation);
        Assert.Equal("pat@org.test", created.Email);
        Assert.Equal("pat@org.test", created.UserName);
    }

    [Fact]
    public async Task CreateCustomer_DuplicateEmail_ReturnsFriendlyErrorAndAssignsNoRole()
    {
        _users.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(
                new IdentityError { Code = "DuplicateUserName", Description = "Username 'x' is already taken." },
                new IdentityError { Code = "DuplicateEmail", Description = "Email 'x' is already taken." }));

        var result = await Service().CreateCustomerAsync(new NewCustomerRequest("A", "B", "x@y.test", "Passw0rd!"), null);

        Assert.False(result.Succeeded);
        Assert.Equal(new[] { "An account with this email address already exists." }, result.Errors);
        _users.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CreateCustomer_WeakPassword_PassesIdentityMessagesThrough()
    {
        _users.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = "PasswordTooShort", Description = "Passwords must be at least 8 characters." }));

        var result = await Service().CreateCustomerAsync(new NewCustomerRequest("A", "B", "x@y.test", "short"), null);

        Assert.False(result.Succeeded);
        Assert.Contains("Passwords must be at least 8 characters.", result.Errors);
    }

    [Fact]
    public async Task CreateCustomer_RoleAssignmentFails_RemovesTheHalfCreatedUser()
    {
        _users.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        _users.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = "RoleError", Description = "No such role." }));
        _users.Setup(m => m.DeleteAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(IdentityResult.Success);

        var result = await Service().CreateCustomerAsync(new NewCustomerRequest("A", "B", "x@y.test", "Passw0rd!"), null);

        Assert.False(result.Succeeded);
        _users.Verify(m => m.DeleteAsync(It.IsAny<ApplicationUser>()), Times.Once);
    }

    [Theory]
    [InlineData(null, AuditActions.CustomerRegistered)]
    [InlineData(CollabFixture.Employee, AuditActions.CustomerCreated)]
    public async Task CreateCustomer_IsAudited_AsRegistrationOrEmployeeCreation(string? actorId, string expectedAction)
    {
        _users.Setup(m => m.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        _users.Setup(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);

        await Service().CreateCustomerAsync(new NewCustomerRequest("A", "B", "x@y.test", "Passw0rd!"), actorId);

        Assert.Equal(expectedAction, (await _f.NewContext().AuditLogs.SingleAsync()).Action);
    }

    [Fact]
    public async Task ListCustomers_ReturnsOnlyCustomersWithTheirActiveShareCounts()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        var list = await Service().ListCustomersAsync();

        Assert.Equal(2, list.Count);
        Assert.DoesNotContain(list, c => c.Id == CollabFixture.Employee || c.Id == CollabFixture.OtherEmployee);
        Assert.Equal(1, list.Single(c => c.Id == CollabFixture.Customer1).ActiveShares);
        Assert.Equal(0, list.Single(c => c.Id == CollabFixture.Customer2).ActiveShares);
    }

    [Fact]
    public async Task ListCustomers_FlagsLockedOutAccounts()
    {
        var user = await _f.Context.Users.SingleAsync(u => u.Id == CollabFixture.Customer2);
        user.LockoutEnd = _f.Clock.GetUtcNow().AddMinutes(5);
        await _f.Context.SaveChangesAsync();

        var list = await Service().ListCustomersAsync();

        Assert.True(list.Single(c => c.Id == CollabFixture.Customer2).IsLockedOut);
        Assert.False(list.Single(c => c.Id == CollabFixture.Customer1).IsLockedOut);
    }
}
