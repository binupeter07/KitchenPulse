using KitchenPulse.Domain.Entities;
using KitchenPulse.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Infrastructure.Tests;

public class OrderLineChangesPersistenceTests
{
    private static readonly DateOnly BusinessDate = new(2026, 10, 20);
    private static readonly DateTime PlacedAtUtc = new(2026, 10, 20, 18, 42, 0, DateTimeKind.Utc);

    private record SeededOrder(Guid SiteId, Guid OrderId, Guid CheeseId, Guid BaconId);

    private static async Task<SeededOrder> SeedOrderAsync(
        TestDatabase testDatabase,
        bool removeCheese,
        bool addBacon,
        bool milkAllergy)
    {
        await using var context = testDatabase.CreateContext();

        var beef = new Ingredient("Beef patty", StockUnit.Each, StorageType.Chilled);
        var cheese = new Ingredient("Cheese slice", StockUnit.Each, StorageType.Chilled);
        cheese.AddAllergen(Allergen.Milk);
        var bacon = new Ingredient("Bacon", StockUnit.Each, StorageType.Chilled);
        bacon.SetExtraPortion(2);

        var classic = new Dish("The Classic", "Classic beef burger", 11.50m, Station.Grill);
        classic.AddIngredient(beef, 1);
        classic.AddIngredient(cheese, 1);

        var site = new Site("Leeds");
        context.Sites.Add(site);
        context.Ingredients.Add(bacon);
        context.Dishes.Add(classic);

        var order = new Order(site.Id, 1, "8", PlacedAtUtc, OrderType.EatIn, BusinessDate);
        var line = order.AddDish(classic, 2);
        if (removeCheese)
        {
            line.RemoveIngredient(cheese);
        }
        if (addBacon)
        {
            line.AddExtra(bacon);
        }
        if (milkAllergy)
        {
            line.AddCustomerAllergy(Allergen.Milk);
        }
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        return new SeededOrder(site.Id, order.Id, cheese.Id, bacon.Id);
    }

    private static async Task<OrderLine> LoadLineAsync(TestDatabase testDatabase, Guid orderId)
    {
        await using var context = testDatabase.CreateContext();
        var order = await context.Orders.SingleAsync(o => o.Id == orderId);
        return Assert.Single(order.Lines);
    }

    [Fact]
    public async Task OrderLine_SaveAndLoad_KeepsRemovedExtrasAndAllergies()
    {
        await using var testDatabase = new TestDatabase();
        await testDatabase.InitializeAsync();
        var seeded = await SeedOrderAsync(testDatabase, removeCheese: true, addBacon: true, milkAllergy: true);

        var line = await LoadLineAsync(testDatabase, seeded.OrderId);

        Assert.Equal([seeded.CheeseId], line.Removed.Select(i => i.Id));
        Assert.Equal(["Cheese slice"], line.Removed.Select(i => i.Name));
        Assert.Equal([seeded.BaconId], line.Extras.Select(i => i.Id));
        Assert.Equal(["Bacon"], line.Extras.Select(i => i.Name));
        Assert.Equal([Allergen.Milk], line.CustomerAllergies);
    }

    [Theory]
    [InlineData("CheeseRemoved")]
    [InlineData("CheeseKept")]
    public async Task OrderLine_LoadedInNewContext_UnsafeIngredientsStillCorrect(string scenario)
    {
        await using var testDatabase = new TestDatabase();
        await testDatabase.InitializeAsync();
        var cheeseRemoved = scenario == "CheeseRemoved";
        var seeded = await SeedOrderAsync(testDatabase, removeCheese: cheeseRemoved, addBacon: false, milkAllergy: true);

        var line = await LoadLineAsync(testDatabase, seeded.OrderId);

        if (cheeseRemoved)
        {
            Assert.Empty(line.UnsafeIngredients);
        }
        else
        {
            Assert.Equal([seeded.CheeseId], line.UnsafeIngredients.Select(i => i.Id));
        }
    }

    [Fact]
    public async Task OrderLine_LoadedInNewContext_SaleMovementsSkipRemovedAndIncludeExtras()
    {
        await using var testDatabase = new TestDatabase();
        await testDatabase.InitializeAsync();
        var seeded = await SeedOrderAsync(testDatabase, removeCheese: true, addBacon: true, milkAllergy: false);

        var line = await LoadLineAsync(testDatabase, seeded.OrderId);
        var movements = line.CreateSaleMovements(seeded.SiteId, PlacedAtUtc, null);

        Assert.Equal(
            [("Beef patty", 2m), ("Bacon", 4m)],
            movements.Select(m => (m.Ingredient.Name, m.Quantity)));
        Assert.DoesNotContain(movements, m => m.Ingredient.Id == seeded.CheeseId);
    }

    [Theory]
    [InlineData("Removed", "PK_OrderLineRemovedIngredients")]
    [InlineData("Extra", "PK_OrderLineExtras")]
    public async Task OrderLineChange_DuplicateIngredientOnSameLine_IsRejected(string kind, string expectedKey)
    {
        await using var testDatabase = new TestDatabase();
        await testDatabase.InitializeAsync();
        var isRemoved = kind == "Removed";
        var seeded = await SeedOrderAsync(testDatabase, removeCheese: isRemoved, addBacon: !isRemoved, milkAllergy: false);
        var line = await LoadLineAsync(testDatabase, seeded.OrderId);
        var ingredientId = isRemoved ? seeded.CheeseId : seeded.BaconId;

        await using var context = testDatabase.CreateContext();
        var exception = await Assert.ThrowsAsync<SqlException>(() =>
            isRemoved
                ? context.Database.ExecuteSqlInterpolatedAsync(
                    $"INSERT INTO OrderLineRemovedIngredients (OrderLineId, IngredientId) VALUES ({line.Id}, {ingredientId})")
                : context.Database.ExecuteSqlInterpolatedAsync(
                    $"INSERT INTO OrderLineExtras (OrderLineId, IngredientId) VALUES ({line.Id}, {ingredientId})"));

        Assert.Contains(expectedKey, exception.Message);
    }

    [Theory]
    [InlineData("Removed", "FK_OrderLineRemovedIngredients_Ingredients_IngredientId")]
    [InlineData("Extra", "FK_OrderLineExtras_Ingredients_IngredientId")]
    public async Task Ingredient_DeleteWhileRemovedOrExtraOnOrder_IsRejected(string kind, string expectedForeignKey)
    {
        await using var testDatabase = new TestDatabase();
        await testDatabase.InitializeAsync();
        var isRemoved = kind == "Removed";
        var seeded = await SeedOrderAsync(testDatabase, removeCheese: isRemoved, addBacon: !isRemoved, milkAllergy: false);
        var ingredientId = isRemoved ? seeded.CheeseId : seeded.BaconId;

        await using var context = testDatabase.CreateContext();

        // The recipe also references the cheese; clear that link so only the order line change can block the delete.
        await context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM RecipeLines WHERE IngredientId = {ingredientId}");

        var ingredient = await context.Ingredients.SingleAsync(i => i.Id == ingredientId);
        context.Ingredients.Remove(ingredient);

        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());

        Assert.Contains(expectedForeignKey, exception.InnerException!.Message);
    }
}
