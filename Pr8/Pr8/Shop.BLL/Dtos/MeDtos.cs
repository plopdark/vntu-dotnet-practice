namespace Shop.BLL.Dtos;

public record MeDto(int UserId, string Email, string Role, int? CustomerId, string? FullName);