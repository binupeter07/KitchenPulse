using KitchenPulse.Domain.Entities;
using KitchenPulse.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace KitchenPulse.Infrastructure.Persistence;

public static class DevelopmentDataSeeder
{
    public static async Task SeedAsync(KitchenPulseDbContext db)
    {
        await SeedSitesAsync(db);
        await SeedMenuAsync(db);
    }

    private static async Task SeedSitesAsync(KitchenPulseDbContext db)
    {
        if (await db.Sites.AnyAsync())
        {
            return;
        }

        db.Sites.AddRange(
            new Site("Athlone"),
            new Site("Waterford"));

        await db.SaveChangesAsync();
    }

    private static async Task SeedMenuAsync(KitchenPulseDbContext db)
    {
        if (await db.Dishes.AnyAsync())
        {
            return;
        }

        // ---------- Ingredients ----------

        var beefPatty = new Ingredient("Beef patty", StockUnit.Each, StorageType.Chilled);

        var bun = new Ingredient("Brioche bun", StockUnit.Each, StorageType.Ambient);
        bun.AddAllergen(Allergen.Gluten);
        bun.AddAllergen(Allergen.Eggs);
        bun.AddAllergen(Allergen.Milk);

        var cheddar = new Ingredient("Cheddar slice", StockUnit.Each, StorageType.Chilled);
        cheddar.AddAllergen(Allergen.Milk);

        var chickenBreast = new Ingredient("Chicken breast", StockUnit.Gram, StorageType.Chilled);

        var batter = new Ingredient("Batter mix", StockUnit.Gram, StorageType.Ambient);
        batter.AddAllergen(Allergen.Gluten);
        batter.AddAllergen(Allergen.Eggs);

        var fries = new Ingredient("Frozen fries", StockUnit.Gram, StorageType.Frozen);

        var onionRings = new Ingredient("Battered onion rings", StockUnit.Gram, StorageType.Frozen);
        onionRings.AddAllergen(Allergen.Gluten);

        var milk = new Ingredient("Whole milk", StockUnit.Milliliter, StorageType.Chilled);
        milk.AddAllergen(Allergen.Milk);

        var iceCream = new Ingredient("Vanilla ice cream", StockUnit.Gram, StorageType.Frozen);
        iceCream.AddAllergen(Allergen.Milk);

        var lettuce = new Ingredient("Romaine lettuce", StockUnit.Gram, StorageType.Chilled);

        var parmesan = new Ingredient("Parmesan", StockUnit.Gram, StorageType.Chilled);
        parmesan.AddAllergen(Allergen.Milk);

        var caesarDressing = new Ingredient("Caesar dressing", StockUnit.Milliliter, StorageType.Chilled);
        caesarDressing.AddAllergen(Allergen.Eggs);
        caesarDressing.AddAllergen(Allergen.Fish);
        caesarDressing.AddAllergen(Allergen.Mustard);
        caesarDressing.AddAllergen(Allergen.Milk);

        var croutons = new Ingredient("Croutons", StockUnit.Gram, StorageType.Ambient);
        croutons.AddAllergen(Allergen.Gluten);

        // ---------- Dishes ----------

        var classicBurger = new Dish("Classic Burger", "Beef patty in a toasted brioche bun", 12.50m, Station.Grill);
        classicBurger.AddIngredient(beefPatty, 1);
        classicBurger.AddIngredient(bun, 1);

        var cheeseburger = new Dish("Cheeseburger", "Classic burger with melted cheddar", 13.50m, Station.Grill);
        cheeseburger.AddIngredient(beefPatty, 1);
        cheeseburger.AddIngredient(bun, 1);
        cheeseburger.AddIngredient(cheddar, 1);

        var chickenTenders = new Dish("Chicken Tenders", "Crispy battered chicken strips", 10.95m, Station.Fryer);
        chickenTenders.AddIngredient(chickenBreast, 180);
        chickenTenders.AddIngredient(batter, 60);

        var friesDish = new Dish("Fries", "Golden skin-on fries", 4.50m, Station.Fryer);
        friesDish.AddIngredient(fries, 200);

        var onionRingsDish = new Dish("Onion Rings", "Crispy battered onion rings", 5.50m, Station.Fryer);
        onionRingsDish.AddIngredient(onionRings, 150);

        var milkshake = new Dish("Vanilla Milkshake", "Thick vanilla shake", 6.50m, Station.Front);
        milkshake.AddIngredient(milk, 250);
        milkshake.AddIngredient(iceCream, 150);

        var caesarSalad = new Dish("Caesar Salad", "Romaine, parmesan, croutons and Caesar dressing", 11.00m, Station.Front);
        caesarSalad.AddIngredient(lettuce, 120);
        caesarSalad.AddIngredient(parmesan, 20);
        caesarSalad.AddIngredient(caesarDressing, 40);
        caesarSalad.AddIngredient(croutons, 30);

        // ---------- Save ----------

        db.Ingredients.AddRange(
            beefPatty, bun, cheddar, chickenBreast, batter, fries, onionRings,
            milk, iceCream, lettuce, parmesan, caesarDressing, croutons);

        db.Dishes.AddRange(
            classicBurger, cheeseburger, chickenTenders, friesDish,
            onionRingsDish, milkshake, caesarSalad);

        await db.SaveChangesAsync();
    }
}