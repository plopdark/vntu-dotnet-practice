namespace Shop.Api.Dtos;

public record CustomerListItemDto(int Id, string FullName, string? Email, string Phone, int OrdersCount);