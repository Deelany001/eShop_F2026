# CIS 3285 Final Project – Option 1: Modified eShop

## Features completed (75 points; 50 required)

| Feature | Points |
|---|---|
| New catalog attribute: **Gender** (Men / Women / Unisex) | 25 |
| Additional filter on the main page: **Gender** | 20 |
| Sales tax (6.5%) and grand total in the **basket** | 10 |
| Sales tax (6.5%) and grand total on each **order** | 10 |
| Additional unit and functional tests | 10 |

## 1. Gender catalog attribute (25)

- `src/Catalog.API/Model/CatalogItem.cs`: new `Gender` property.
- `src/Catalog.API/Infrastructure/EntityConfigurations/CatalogItemEntityTypeConfiguration.cs`: max length 20.
- `src/Catalog.API/Apis/CatalogApi.cs`: `CreateItem()` copies `Gender`.
- `src/Catalog.API/Infrastructure/CatalogContextSeed.cs`: `CatalogSourceEntry.Gender` is seeded. It also back-fills
  Gender for a catalog seeded before this change, because the Postgres container is persistent.
- `src/Catalog.API/Setup/catalog.json`: every item has a `"Gender"` value (18 Men, 16 Women, 67 Unisex).
- `src/Catalog.API/Infrastructure/Migrations/20261218000000_PendingChanges*.cs` and the model snapshot add the `Gender`
  column. This is the migration that `dotnet ef migrations add PendingChanges` produces. It runs automatically when Catalog.API starts.
- `src/WebAppComponents/Catalog/CatalogItem.cs`: `Gender` added.
- `src/WebAppComponents/Catalog/CatalogListItem.razor` (+ `.css`): gender chip in the top-right corner of each product card.
- `src/WebApp/Components/Pages/Item/ItemPage.razor`: gender shown on the product detail page.

## 2. Gender filter (20)

- API: `GET /api/catalog/items?gender=Women` (v2). Repeat `gender=` to select more than one.
  `GET /api/catalog/items/facets` now also returns `genderCounts` / `genderTotal`.
- `src/WebAppComponents/Services/CatalogService.cs`: new overloads that take `string[]? genders`.
- `src/WebAppComponents/Catalog/CatalogSearch.razor`: new **Gender** filter group with counts. It combines with Brand and Type.
- `src/WebApp/Components/Pages/Catalog/Catalog.razor`: reads `?gender=` from the URL and passes it on.

## 3. Sales tax in the basket (10)

- `src/WebApp/Components/Pages/Cart/CartPage.razor` (+ `.css`): the summary panel on the right now shows Total,
  Sales Tax (6.5%) and Grand Total. Log in and add items to see it.

## 4. Sales tax on orders (10)

- `Order.GetSalesTax()` and `Order.GetGrandTotal()` come after `GetTotal()` in
  `src/Ordering.Domain/AggregatesModel/OrderAggregate/Order.cs`.
- `OrderDraftDTO` (`CreateOrderDraftCommandHandler.cs`) has `SalesTax` and `GrandTotal`.
- `OrderQueries.cs` / `OrderViewModel.cs`: order details and order summaries include `SalesTax` and `GrandTotal`.
- `src/WebApp/Components/Pages/User/Orders.razor`: the Orders page shows Sales Tax and Grand Total columns.

## 5. Tests (10)

- `tests/Ordering.UnitTests/Domain/OrderAggregateTest.cs`: 5 tests for `GetSalesTax()` / `GetGrandTotal()`
  (basic, multiple items, rounding, empty order).
- `tests/Ordering.UnitTests/Application/CreateOrderDraftCommandHandlerTest.cs`: 2 tests for the draft DTO's tax fields.
- `tests/Catalog.FunctionalTests/CatalogApiTests.cs`: 5 tests for the gender filter, facets and saving Gender.
- `e2e/CartTest.spec.ts`: Playwright cart test updated to check Total, Sales Tax and Grand Total.

## Run it

```console
dotnet build eShop.Web.slnf
dotnet test --solution eShop.Web.slnf
aspire run
```

If the catalog was already seeded before this change, the Catalog API back-fills gender on startup.
For a completely clean catalog, stop the app, delete the `postgres` container in Docker Desktop, and run `aspire run` again.
