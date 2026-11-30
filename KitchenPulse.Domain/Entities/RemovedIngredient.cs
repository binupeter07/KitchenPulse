namespace KitchenPulse.Domain.Entities;

public sealed class RemovedIngredient
{
    public Ingredient Ingredient { get; private set; }

    private RemovedIngredient()
    {
        Ingredient = null!;
    }

    internal RemovedIngredient(Ingredient ingredient)
    {
        ArgumentNullException.ThrowIfNull(ingredient);
        Ingredient = ingredient;
    }
}
