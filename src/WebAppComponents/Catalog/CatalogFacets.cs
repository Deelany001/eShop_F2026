namespace eShop.WebAppComponents.Catalog;

public record CatalogFacetCount(int Id, int Count);

public record CatalogGenderFacetCount(string Gender, int Count);

public record CatalogFacets(
    IReadOnlyList<CatalogFacetCount> BrandCounts,
    IReadOnlyList<CatalogFacetCount> TypeCounts,
    int BrandTotal,
    int TypeTotal,
    IReadOnlyList<CatalogGenderFacetCount>? GenderCounts = null,
    int GenderTotal = 0);
