using System.ComponentModel.DataAnnotations;
using Shop.DAL.Entities;
using Shop.BLL.Common;

namespace Shop.BLL.Dtos;

public record OrderListItemDto(
    int Id, string CustomerName, DateTime CreatedAt, OrderStatus Status, int ItemsCount, decimal Total);

public record OrderItemDto(int Id, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public record OrderDetailsDto(
    int Id, int CustomerId, string CustomerName, DateTime CreatedAt, OrderStatus Status,
    List<OrderItemDto> Items, decimal Total);

public class OrderQuery : PageQuery
{
    public OrderStatus? Status { get; set; }
    public int? CustomerId { get; set; }
    public bool Desc { get; set; } = true; 
}

public record CreateOrderDto(
    [Range(1, int.MaxValue)] int? CustomerId);

public record AddOrderItemDto(
    [Range(1, int.MaxValue)] int ProductId,
    [Range(1, 100)] int Quantity);

public record UpdateOrderItemDto(
    [Range(1, 100)] int Quantity);
