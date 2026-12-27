using KitchenPulse.Domain.Enums;

namespace KitchenPulse.Application.Ingredients;

public sealed record IngredientResponse(Guid Id, string Name, IReadOnlyList<Allergen> Allergens);
