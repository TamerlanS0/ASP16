using Project.Entities;

namespace Project.DTOs;

public record InvoiceRowDto(string Service, decimal Quantity, decimal Amount);
public record CreateInvoiceDto(Guid CustomerId, DateTimeOffset StartDate, DateTimeOffset EndDate, List<InvoiceRowDto> Rows, string? Comment);
public record InvoiceResponseDto(Guid Id, Guid CustomerId, decimal TotalSum, InvoiceStatus Status, List<InvoiceRowDto> Rows, DateTimeOffset CreatedAt);