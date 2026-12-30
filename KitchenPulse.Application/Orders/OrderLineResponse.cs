using KitchenPulse.Domain.Enums;

namespace KitchenPulse.Application.Orders;

public sealed record OrderLineResponse(
    Guid Id,
    string DishName,
    Station Station,
    int Quantity,
    Course Course,
    bool IsSent,
    bool IsDone,
    IReadOnlyList<string> RemovedIngredients,
    IReadOnlyList<Allergen> CustomerAllergies
);
