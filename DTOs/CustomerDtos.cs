namespace Project.DTOs;

public record CreateCustomerDto(string Name, string Email, string? Address, string? PhoneNumber);
public record CustomerResponseDto(Guid Id, string Name, string Email, string? Address, string? PhoneNumber);