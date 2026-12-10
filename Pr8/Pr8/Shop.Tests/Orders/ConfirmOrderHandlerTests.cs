using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Features.Orders;
using Shop.DAL.Entities;
using Shop.Tests.Helpers;

namespace Shop.Tests.Orders;

public class ConfirmOrderHandlerTests : IDisposable
{
    private readonly TestDb _db = new();
    private readonly ICurrentUser _admin = TestData.CurrentUser(1, RoleNames.Admin);

    public void Dispose() => _db.Dispose();

    private ConfirmOrderHandler CreateHandler() => new(_db.Context, _admin);

    [Fact]
    public async Task Handle_OrderWithItems_ConfirmsAndReducesStock()
    {
        var phone = TestData.AddProduct(_db.Context, stock: 10);
        var cable = TestData.AddProduct(_db.Context, stock: 4);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        TestData.AddItem(_db.Context, order, phone, 3);
        TestData.AddItem(_db.Context, order, cable, 4);
        await _db.Context.SaveChangesAsync();

        await CreateHandler().Handle(new ConfirmOrderCommand(order.Id), CancellationToken.None);

        _db.Context.ChangeTracker.Clear();
        var saved = await _db.Context.Orders.SingleAsync(o => o.Id == order.Id);
        Assert.Equal(OrderStatus.Confirmed, saved.Status);
        Assert.Equal(7, (await _db.Context.Products.SingleAsync(p => p.Id == phone.Id)).Stock);
        Assert.Equal(0, (await _db.Context.Products.SingleAsync(p => p.Id == cable.Id)).Stock);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsNotFound()
    {
        var act = () => CreateHandler().Handle(new ConfirmOrderCommand(999), CancellationToken.None);

        await Assert.ThrowsAsync<NotFoundException>(act);
    }

    [Fact]
    public async Task Handle_EmptyOrder_ThrowsBusinessRule()
    {
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        await _db.Context.SaveChangesAsync();

        var act = () => CreateHandler().Handle(new ConfirmOrderCommand(order.Id), CancellationToken.None);

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(act);
        Assert.Contains("без позицій", ex.Message);

        _db.Context.ChangeTracker.Clear();
        var saved = await _db.Context.Orders.SingleAsync(o => o.Id == order.Id);
        Assert.Equal(OrderStatus.New, saved.Status);
    }

    [Fact]
    public async Task Handle_NotEnoughStock_ThrowsBusinessRuleAndKeepsStock()
    {
        var product = TestData.AddProduct(_db.Context, stock: 30);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        TestData.AddItem(_db.Context, order, product, 31);
        await _db.Context.SaveChangesAsync();

        var act = () => CreateHandler().Handle(new ConfirmOrderCommand(order.Id), CancellationToken.None);

        await Assert.ThrowsAsync<BusinessRuleException>(act);
        _db.Context.ChangeTracker.Clear();
        Assert.Equal(30, (await _db.Context.Products.SingleAsync(p => p.Id == product.Id)).Stock);
        Assert.Equal(OrderStatus.New, (await _db.Context.Orders.SingleAsync(o => o.Id == order.Id)).Status);
    }

    [Theory]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Cancelled)]
    public async Task Handle_OrderNotNew_ThrowsConflict(OrderStatus status)
    {
        var product = TestData.AddProduct(_db.Context, stock: 10);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context), status);
        TestData.AddItem(_db.Context, order, product, 1);
        await _db.Context.SaveChangesAsync();

        var act = () => CreateHandler().Handle(new ConfirmOrderCommand(order.Id), CancellationToken.None);

        await Assert.ThrowsAsync<ConflictException>(act);
    }
}
