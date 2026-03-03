using Alachisoft.NCache.Client;
using Alachisoft.NCache.Sample.Data;
using System.Collections;

string cacheName = "ctPartitionedReplicaCache";

var cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");

DisplayCacheItems();


void DisplayCacheItems()
{
    Console.WriteLine($"\nCache Count: {cache.Count}");

    var products = new Dictionary<int, Product>();
    var suppliers = new Dictionary<int, Supplier>();

    foreach (DictionaryEntry entry in cache)
    {
        string? key = entry.Key as string;

        try
        {

            switch (cache.Get<object>(key))
            {
                case Supplier s:
                    suppliers[s.SupplierID] = s;
                    break;

                case Product p:
                    products[p.ProductID] = p;
                    break;

                default:
                    Console.WriteLine($"Unknown type in cache for key: {key}");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving object for key {key}: {ex.Message}");
        }
    }

    Console.WriteLine("\nList of Products in cache: ");
    foreach (var p in products.OrderBy(x => x.Key))
    {
        PrintProductDetails(p.Value);
    }

    Console.WriteLine("\nList of Suppliers in cache: ");
    foreach (var s in suppliers.OrderBy(x => x.Key))
    {
        PrintSupplierDetails(s.Value);
    }
}
void PrintSupplierDetails(Supplier cachedSupplier)
{
    if (cachedSupplier == null) return;

    Console.Write($"ID: {cachedSupplier.SupplierID}");
    Console.Write($"\tCompanyName: {cachedSupplier.CompanyName}");
    Console.Write($"\tContactName: {cachedSupplier.ContactName}");
    Console.WriteLine($"\tAddress: {cachedSupplier.Address}");
}

void PrintProductDetails(Product cachedProduct)
{
    if (cachedProduct == null) return;

    Console.Write($"ID: {cachedProduct.ProductID}");
    Console.Write($"\tUnitsAvailable: {cachedProduct.UnitsAvailable}");
    Console.Write($"\tUnitPrice: {cachedProduct.UnitPrice}");
    Console.WriteLine($"\tName: {cachedProduct.ProductName}");
}

