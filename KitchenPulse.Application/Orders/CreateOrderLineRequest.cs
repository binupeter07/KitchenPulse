using KitchenPulse.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace KitchenPulse.Application.Orders;

public sealed record CreateOrderLineRequest(
    Guid DishId,
    [Range(1, 50)] int Quantity,
    Course Course = Course.Main,
    IReadOnlyList<Guid>? RemovedIngredientIds = null,
    IReadOnlyList<Allergen>? Allergies = null);