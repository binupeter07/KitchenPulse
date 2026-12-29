using KitchenPulse.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace KitchenPulse.Application.Orders;

public sealed record CreateOrderRequest(
    Guid SiteId,
    OrderType OrderType,
    DateOnly BusinessDate,
    [MinLength(1)] IReadOnlyList<CreateOrderLineRequest> Lines,
    [StringLength(20)] string? Table = null);