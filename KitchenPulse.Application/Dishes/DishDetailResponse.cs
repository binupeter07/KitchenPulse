using KitchenPulse.Domain.Enums;

namespace KitchenPulse.Application.Dishes;

public sealed record DishDetailResponse(Guid Id, string Name, string Description, decimal Price, Station Station, IReadOnlyList< Allergen> Allergens);
