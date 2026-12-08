namespace Hms.Tests.Collab;

public class AccessPolicyTests : IDisposable
{
    private readonly CollabFixture _f = new();

    public void Dispose() => _f.Dispose();

    [Fact]
    public async Task CanCustomerView_SharedCustomer_IsTrue()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.True(await _f.Access.CanCustomerViewAsync(review.Id, CollabFixture.Customer1));
    }

    [Fact]
    public async Task CanCustomerView_UnsharedReview_IsFalse()
    {
        var review = _f.AddReview();

        Assert.False(await _f.Access.CanCustomerViewAsync(review.Id, CollabFixture.Customer1));
    }

    [Fact]
    public async Task CanCustomerView_OtherCustomer_IsFalse()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.False(await _f.Access.CanCustomerViewAsync(review.Id, CollabFixture.Customer2));
    }

    [Fact]
    public async Task CanCustomerView_AfterRevoke_IsFalse()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        var share = _f.Context.Shares.Single();
        await _f.Shares.RevokeAsync(review.Id, share.Id, CollabFixture.Employee);

        Assert.False(await _f.Access.CanCustomerViewAsync(review.Id, CollabFixture.Customer1));
    }

    [Fact]
    public async Task CanCustomerView_AfterReshare_IsTrueAgain()
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);
        await _f.Shares.RevokeAsync(review.Id, _f.Context.Shares.Single().Id, CollabFixture.Employee);
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.True(await _f.Access.CanCustomerViewAsync(review.Id, CollabFixture.Customer1));
    }

    [Fact]
    public async Task CanCustomerView_NonexistentReview_IsFalse() =>
        Assert.False(await _f.Access.CanCustomerViewAsync(404, CollabFixture.Customer1));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task CanCustomerView_MissingCustomerId_IsFalse(string? customerId)
    {
        var review = _f.AddReview();
        await _f.Shares.ShareAsync(review.Id, CollabFixture.Customer1, CollabFixture.Employee);

        Assert.False(await _f.Access.CanCustomerViewAsync(review.Id, customerId));
    }

    [Fact]
    public async Task IsReviewOwner_OnlyTheCreatorIsTrue()
    {
        var review = _f.AddReview(ownerId: CollabFixture.Employee);

        Assert.True(await _f.Access.IsReviewOwnerAsync(review.Id, CollabFixture.Employee));
        Assert.False(await _f.Access.IsReviewOwnerAsync(review.Id, CollabFixture.OtherEmployee));
        Assert.False(await _f.Access.IsReviewOwnerAsync(review.Id, CollabFixture.Customer1));
        Assert.False(await _f.Access.IsReviewOwnerAsync(review.Id, null));
        Assert.False(await _f.Access.IsReviewOwnerAsync(999, CollabFixture.Employee));
    }
}
