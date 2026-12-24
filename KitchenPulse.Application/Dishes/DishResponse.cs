using KitchenPulse.Domain.Enums;

namespace KitchenPulse.Application.Dishes;

public sealed record DishResponse(Guid Id, string Name, string Description, decimal Price, Station Station);