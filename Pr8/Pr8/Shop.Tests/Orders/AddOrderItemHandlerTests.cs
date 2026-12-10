using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.BLL.Features.Orders;
using Shop.DAL.Entities;
using Shop.Tests.Helpers;

namespace Shop.Tests.Orders;

public class AddOrderItemHandlerTests : IDisposable
{
    private readonly TestDb _db = new();
    private readonly ICurrentUser _admin = TestData.CurrentUser(1, RoleNames.Admin);

    public void Dispose() => _db.Dispose();

    private AddOrderItemHandler CreateHandler() => new(_db.Context, _admin);

    [Fact]
    public async Task Handle_EnoughStock_AddsItem()
    {
        var product = TestData.AddProduct(_db.Context, stock: 10, price: 250m);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        await _db.Context.SaveChangesAsync();

        var result = await CreateHandler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(product.Id, 3)), CancellationToken.None);

        _db.Context.ChangeTracker.Clear();
        var item = await _db.Context.OrderItems.SingleAsync(i => i.OrderId == order.Id);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(3, item.Quantity);
        Assert.Equal(250m, item.UnitPrice);
        Assert.Equal(750m, result.LineTotal);
    }

    [Fact]
    public async Task Handle_OrderNotFound_ThrowsNotFound()
    {
        var product = TestData.AddProduct(_db.Context);
        await _db.Context.SaveChangesAsync();

        var act = () => CreateHandler().Handle(
            new AddOrderItemCommand(999, new AddOrderItemDto(product.Id, 1)), CancellationToken.None);

        await Assert.ThrowsAsync<NotFoundException>(act);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(5, 6)]
    [InlineData(10, 100)]
    public async Task Handle_NotEnoughStock_ThrowsBusinessRule(int stock, int quantity)
    {
        var product = TestData.AddProduct(_db.Context, stock: stock);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        await _db.Context.SaveChangesAsync();

        var act = () => CreateHandler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(product.Id, quantity)), CancellationToken.None);

        await Assert.ThrowsAsync<BusinessRuleException>(act);
        _db.Context.ChangeTracker.Clear();
        Assert.False(await _db.Context.OrderItems.AnyAsync());
    }

    [Fact]
    public async Task Handle_QuantityEqualsStock_AddsItem()
    {
        var product = TestData.AddProduct(_db.Context, stock: 5);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        await _db.Context.SaveChangesAsync();

        await CreateHandler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(product.Id, 5)), CancellationToken.None);

        _db.Context.ChangeTracker.Clear();
        Assert.Equal(1, await _db.Context.OrderItems.CountAsync());
    }

    [Fact]
    public async Task Handle_ProductAlreadyInOrder_ThrowsConflict()
    {
        var product = TestData.AddProduct(_db.Context, stock: 10);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context));
        TestData.AddItem(_db.Context, order, product, 1);
        await _db.Context.SaveChangesAsync();

        var act = () => CreateHandler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(product.Id, 1)), CancellationToken.None);
        
        await Assert.ThrowsAsync<ConflictException>(act);
    }

    [Theory]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Cancelled)]
    public async Task Handle_OrderNotNew_ThrowsConflict(OrderStatus status)
    {
        var product = TestData.AddProduct(_db.Context, stock: 10);
        var order = TestData.AddOrder(_db.Context, TestData.AddCustomer(_db.Context), status);
        await _db.Context.SaveChangesAsync();

        var act = () => CreateHandler().Handle(
            new AddOrderItemCommand(order.Id, new AddOrderItemDto(product.Id, 1)), CancellationToken.None);

        await Assert.ThrowsAsync<ConflictException>(act);
    }
}
