using KitchenPulse.Domain.Entities;
using KitchenPulse.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Infrastructure.Tests;

public class UtcDateTimePersistenceTests
{
    private static readonly DateOnly BusinessDate = new(2026, 10, 20);
    private static readonly DateTime SavedAtUtc = new(2026, 7, 1, 12, 30, 45, DateTimeKind.Utc);

    [Fact]
    public async Task Order_LoadedInNewContext_PlacedAtUtcIsUtc()
    {
        await using var testDatabase = new TestDatabase();
        await testDatabase.InitializeAsync();

        Guid orderId;
        await using (var context = testDatabase.CreateContext())
        {
            var site = new Site("Leeds");
            context.Sites.Add(site);
            var order = new Order(site.Id, 1, "8", SavedAtUtc, OrderType.EatIn, BusinessDate);
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            orderId = order.Id;
        }

        await using var readContext = testDatabase.CreateContext();
        var loaded = await readContext.Orders.SingleAsync(o => o.Id == orderId);

        Assert.Equal(DateTimeKind.Utc, loaded.PlacedAtUtc.Kind);
        Assert.Equal(SavedAtUtc, loaded.PlacedAtUtc);
    }

    [Fact]
    public async Task StockMovement_LoadedInNewContext_OccurredAtUtcIsUtc()
    {
        await using var testDatabase = new TestDatabase();
        await testDatabase.InitializeAsync();

        Guid movementId;
        await using (var context = testDatabase.CreateContext())
        {
            var site = new Site("Leeds");
            var flour = new Ingredient("Flour", StockUnit.Each, StorageType.Ambient);
            context.Sites.Add(site);
            context.Ingredients.Add(flour);
            var movement = StockMovement.Delivery(site.Id, flour, 10m, SavedAtUtc, "DEL-1");
            context.StockMovements.Add(movement);
            await context.SaveChangesAsync();
            movementId = movement.Id;
        }

        await using var readContext = testDatabase.CreateContext();
        var loaded = await readContext.StockMovements.SingleAsync(m => m.Id == movementId);

        Assert.Equal(DateTimeKind.Utc, loaded.OccurredAtUtc.Kind);
        Assert.Equal(SavedAtUtc, loaded.OccurredAtUtc);
    }
}
