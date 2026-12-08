using Hms.Web.Auth;

namespace Hms.Tests.Baseline;

public class DevAuthTests
{
    [Theory]
    [InlineData("employee", Roles.Employee)]
    [InlineData("CUSTOMER1", Roles.Customer)]
    [InlineData("customer2", Roles.Customer)]
    public void FindByKey_ReturnsExpectedRole_IgnoringCase(string key, string expectedRole)
    {
        var user = DemoUsers.FindByKey(key);

        Assert.NotNull(user);
        Assert.Equal(expectedRole, user!.Role);
    }

    [Fact]
    public void FindByKey_UnknownKey_ReturnsNull() => Assert.Null(DemoUsers.FindByKey("nobody"));
}
