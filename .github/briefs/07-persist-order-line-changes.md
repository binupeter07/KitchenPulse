CONTEXT:
OrderLine (#OrderLine.cs) has three lists the customer controls: removed ingredients
(_removed, e.g. "no cheese"), extras (_extras, e.g. "+ bacon") and customer allergies
(_customerAllergies, e.g. Milk). None of them are stored in the database yet, so when an order
is loaded again, they come back empty. That is a food-safety problem: the kitchen would see
a plain Classic and put the cheese back on for a customer with a milk allergy.
_removed and _extras hold Ingredient objects, so they need small wrapper classes to be stored
as rows with foreign keys. Follow the pattern in #Ingredient.cs and #IngredientAllergen.cs:
wrapper rows inside the class, a plain list for everyone outside.
_customerAllergies holds simple Allergen values that only travel with their line, so it can be
stored in one column, like _collectedCourses on Order.
This is a refactoring of OrderLine's inside: its public properties and methods must not change,
so the existing tests prove nothing broke.
Add the new mappings in #OrderConfiguration.cs, following its existing style.

GOAL:
Store each order line's removed ingredients, extras and customer allergies in SQL Server,
so that a reloaded order comes back exactly as it was entered, and its allergy checks
(UnsafeIngredients) still give the right answer.

RULES:
Domain:
- New class Domain/Entities/RemovedIngredient.cs: a small sealed class that holds one Ingredient.
  Only OrderLine creates it (internal constructor, rejects null), and it has a private
  parameterless constructor for EF (Ingredient = null!, like RecipeLine).
- New class Domain/Entities/ExtraIngredient.cs: the same shape, for one extra ingredient.
- OrderLine (#OrderLine.cs): _removed becomes a List<RemovedIngredient>,
  and _extras a List<ExtraIngredient>.
- Removed and Extras still return plain lists of Ingredient, unwrapping the slips
  (the same way Ingredient.Allergens unwraps IngredientAllergen).
- Every "is this ingredient already in the list?" check compares Ingredient.Id, not whole objects.
  This includes RemoveIngredient, AddExtra, RemoveUnsafeIngredients, IngredientsOnPlate
  and CreateSaleMovements.
- _customerAllergies stays a List<Allergen>, unchanged.
- OrderLine's public properties and methods must not change.

OrderConfiguration (#OrderConfiguration.cs), inside the existing OrderLines mapping:
- Removed ingredients: OwnsMany on the private field "_removed", table "OrderLineRemovedIngredients".
  Shadow foreign key "OrderLineId" back to the line (deleting a line deletes its slips).
  Key: (OrderLineId, IngredientId), so the same ingredient can't be removed twice on one line.
  Map the Ingredient navigation with a shadow foreign key "IngredientId", required,
  DeleteBehavior.Restrict, and AutoInclude it (so its allergens load for the allergy checks).
- Extras: the same, on the private field "_extras", table "OrderLineExtras".
- Customer allergies: store the private field _customerAllergies as a simple list in one column
  "CustomerAllergies", the same way _collectedCourses is stored on Order.
- Keep ignoring the public views Removed, Extras and CustomerAllergies (they show the private
  fields, which are now mapped), and the calculated properties.

ACCEPTANCE:
Domain:
- All existing tests in KitchenPulse.Domain.Tests pass without being changed
  (they prove OrderLine still behaves exactly the same from the outside).

New tests in KitchenPulse.Infrastructure.Tests/OrderLineChangesPersistenceTests.cs:
- OrderLine_SaveAndLoad_KeepsRemovedExtrasAndAllergies
  (the table 8 story: a Classic with no cheese, extra bacon and a milk allergy;
  load it in a new context and check all three came back)
- OrderLine_LoadedInNewContext_UnsafeIngredientsStillCorrect ([Theory]: "CheeseRemoved", "CheeseKept";
  with a milk allergy, UnsafeIngredients must be empty when the cheese was removed,
  and must contain the cheese when it wasn't)
- OrderLine_LoadedInNewContext_SaleMovementsSkipRemovedAndIncludeExtras
  (no sale movement for the removed cheese, and one for the extra bacon)
- OrderLineChange_DuplicateIngredientOnSameLine_IsRejected ([Theory]: "Removed", "Extra";
  raw SQL; SqlException naming PK_OrderLineRemovedIngredients or PK_OrderLineExtras)
- Ingredient_DeleteWhileRemovedOrExtraOnOrder_IsRejected ([Theory]: "Removed", "Extra";
  DbUpdateException naming the failing foreign key)

Everything else:
- All existing tests still pass after I add the migration.

OUT OF SCOPE:
- Don't create or run migrations, and don't run Update-Database (I will do the migration myself).
- In the Domain, only change OrderLine.cs and add RemovedIngredient.cs and ExtraIngredient.cs.
- Don't change any existing test. If one fails, stop and tell me; don't edit the test to make it pass.
- Don't change Application or Api.

STEPS:
1. Explain your plan. Wait for my OK.
2. Domain refactoring: add the two slip classes and change OrderLine's inside.
   Run all Domain tests and show me they still pass, without changing any test. Wait for my OK.
3. Add the configuration changes. Rebuild and show me the changed files. Wait for my OK.
4. I will review the code and add the migration myself. Wait until I tell you it's done.
5. Write the persistence tests. Rebuild first, then run all tests (Domain and Infrastructure)
   and show me the fresh results.