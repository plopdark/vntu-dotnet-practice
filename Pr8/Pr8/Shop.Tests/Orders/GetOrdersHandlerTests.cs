using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.BLL.Features.Orders;
using Shop.DAL.Entities;
using Shop.Tests.Helpers;

namespace Shop.Tests.Orders;

public class GetOrdersHandlerTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private async Task<(Customer Me, Customer Other)> SeedAsync()
    {
        var me = TestData.AddCustomer(_db.Context, userId: 10);
        var other = TestData.AddCustomer(_db.Context, userId: 20);
        TestData.AddOrder(_db.Context, me);
        TestData.AddOrder(_db.Context, me, OrderStatus.Confirmed);
        TestData.AddOrder(_db.Context, other);
        await _db.Context.SaveChangesAsync();
        return (me, other);
    }

    [Fact]
    public async Task Handle_Customer_ReturnsOnlyOwnOrders()
    {
        var (me, _) = await SeedAsync();
        var handler = new GetOrdersHandler(_db.Context, TestData.CurrentUser(10, RoleNames.Customer));

        var result = await handler.Handle(new GetOrdersQuery(new OrderQuery()), CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, o => Assert.Equal(me.FullName, o.CustomerName));
    }

    [Fact]
    public async Task Handle_CustomerFiltersByOtherCustomer_StillReturnsOnlyOwnOrders()
    {
        var (me, other) = await SeedAsync();
        var handler = new GetOrdersHandler(_db.Context, TestData.CurrentUser(10, RoleNames.Customer));

        var result = await handler.Handle(
            new GetOrdersQuery(new OrderQuery { CustomerId = other.Id }), CancellationToken.None);

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, o => Assert.Equal(me.FullName, o.CustomerName));
    }

    [Theory]
    [InlineData(RoleNames.Staff)]
    [InlineData(RoleNames.Admin)]
    public async Task Handle_Staff_ReturnsAllOrders(string role)
    {
        await SeedAsync();
        var handler = new GetOrdersHandler(_db.Context, TestData.CurrentUser(1, role));

        var result = await handler.Handle(new GetOrdersQuery(new OrderQuery()), CancellationToken.None);

        Assert.Equal(3, result.TotalCount);
    }
}
