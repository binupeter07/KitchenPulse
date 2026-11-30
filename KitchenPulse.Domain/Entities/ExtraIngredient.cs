namespace KitchenPulse.Domain.Entities;

public sealed class ExtraIngredient
{
    public Ingredient Ingredient { get; private set; }

    private ExtraIngredient()
    {
        Ingredient = null!;
    }

    internal ExtraIngredient(Ingredient ingredient)
    {
        ArgumentNullException.ThrowIfNull(ingredient);
        Ingredient = ingredient;
    }
}
