using KitchenPulse.Domain.Common;
using KitchenPulse.Domain.Enums;

namespace KitchenPulse.Domain.Entities;

public class OrderLine
{
    private readonly List<RemovedIngredient> _removed = new();
    private readonly List<ExtraIngredient> _extras = new();
    private readonly List<Allergen> _customerAllergies = new();


    public Guid Id { get; private set; }
    public Dish Dish { get; private set; }
    public int Quantity { get; private set; }
    public Course Course { get; private set; }
    public bool IsDone { get; private set; }
    public bool IsSent { get; private set; }
    public IReadOnlyCollection<Ingredient> Removed => _removed.Select(r => r.Ingredient).ToList();
    public IReadOnlyCollection<Ingredient> Extras => _extras.Select(e => e.Ingredient).ToList();
    public IReadOnlyCollection<Allergen> CustomerAllergies => _customerAllergies;
    public bool HasCustomerAllergy => _customerAllergies.Any();
    public IReadOnlyCollection<Allergen> Allergens => IngredientsOnPlate
        .SelectMany(i => i.Allergens)
        .Distinct()
        .ToList();
    public IReadOnlyCollection<Allergen> UnsafeAllergens => Allergens
        .Intersect(CustomerAllergies)
        .ToList();
    public IReadOnlyCollection<Ingredient> UnsafeIngredients => IngredientsOnPlate
        .Where(i => i.Allergens.Any(a => _customerAllergies.Contains(a)))
        .ToList();


    private IEnumerable<Ingredient> IngredientsOnPlate => Dish.RecipeLines
        .Select(rl => rl.Ingredient)
        .Where(i => !_removed.Any(r => r.Ingredient.Id == i.Id))
        .Concat(_extras.Select(e => e.Ingredient));


    private OrderLine()
    {
        Dish = null!;
    }

    public OrderLine(Dish dish, int quantity, Course course = Course.Main)
    {
        ArgumentNullException.ThrowIfNull(dish);
        Guard.EnumDefined(course, nameof(course));

        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        }

        Id = Guid.CreateVersion7();
        Dish = dish;
        Quantity = quantity;
        Course = course;
    }

    public void RemoveIngredient(Ingredient ingredient)
    {
        ArgumentNullException.ThrowIfNull(ingredient);

        bool isInDish = Dish.RecipeLines.Any(rl => rl.Ingredient.Id == ingredient.Id);

        if (!isInDish)
        {
            throw new ArgumentException($"There is no {ingredient.Name} in {Dish.Name}.", nameof(ingredient));
        }

        if (_extras.Any(e => e.Ingredient.Id == ingredient.Id))
        {
            throw new InvalidOperationException($"{ingredient.Name} can't be added as an extra and removed at the same time.");
        }

        if (!_removed.Any(r => r.Ingredient.Id == ingredient.Id))
        {
            _removed.Add(new RemovedIngredient(ingredient));
        }
    }

    public void AddExtra(Ingredient ingredient)
    {
        ArgumentNullException.ThrowIfNull(ingredient);

        if (_removed.Any(r => r.Ingredient.Id == ingredient.Id))
        {
            throw new InvalidOperationException($"{ingredient.Name} can't be removed and added as an extra at the same time.");
        }

        if (ingredient.ExtraPortion <= 0)
        {
            throw new InvalidOperationException($"{ingredient.Name} has no extra portion set.");
        }

        if (!_extras.Any(e => e.Ingredient.Id == ingredient.Id))
        {
            _extras.Add(new ExtraIngredient(ingredient));
        }
    }

    public void RemoveUnsafeIngredients()
    {
        foreach (var ingredient in UnsafeIngredients)
        {
            if (_extras.Any(e => e.Ingredient.Id == ingredient.Id))
            {
                _extras.RemoveAll(e => e.Ingredient.Id == ingredient.Id);
            }
            else
            {
                RemoveIngredient(ingredient);
            }
        }
    }
    public void AddCustomerAllergy(Allergen allergen)
    {
        Guard.EnumDefined(allergen, nameof(allergen));

        if (!_customerAllergies.Contains(allergen))
        {
            _customerAllergies.Add(allergen);
        }
    }

    public void MarkDone()
    {
        IsDone = true;
    }


    public void MarkSent()
    {
        IsSent = true;
    }

    public IReadOnlyCollection<StockMovement> CreateSaleMovements(Guid siteId, DateTime occurredAtUtc, string? reference)
    {
        var movements = new List<StockMovement>();

        foreach (var recipeLine in Dish.RecipeLines)
        {
            if (!_removed.Any(r => r.Ingredient.Id == recipeLine.Ingredient.Id))
            {
                var amount = recipeLine.Quantity * Quantity;
                movements.Add(StockMovement.Sale(siteId, recipeLine.Ingredient, amount, occurredAtUtc, reference));
            }
        }

        foreach (var extra in _extras.Select(e => e.Ingredient))
        {
            var amount = extra.ExtraPortion * Quantity;
            movements.Add(StockMovement.Sale(siteId, extra, amount, occurredAtUtc, reference));
        }

        return movements;
    }
}