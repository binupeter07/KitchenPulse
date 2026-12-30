using KitchenPulse.Domain.Enums;

namespace KitchenPulse.Application.Orders;

public sealed record OrderResponse(
    Guid Id,
    int OrderNumber,
    OrderType OrderType,
    string? Table,
    DateOnly BusinessDate,
    DateTime PlacedAtUtc,
    IReadOnlyList<OrderLineResponse> Lines
);
