using Alachisoft.NCache.Client;
using Alachisoft.NCache.Sample.Data;

string cacheName = "ctPartitionedReplicaCache";

var cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");
Console.WriteLine("Hello, World!");

// Generating and inserting sample products into cache for demonstration
AddSampleData();

// Running queries
RunQueries();

// Dispose the cache once all operations are complete
cache?.Dispose();

/// ------------------------------------------------------------------------------
/// <summary>
/// Connects to a running cache and returns its handle


/// ------------------------------------------------------------------------------
/// <summary>
/// Method to generate sample products and add them to the cache
/// </summary>
void AddSampleData()
{
    try
    {
        Console.WriteLine("\nLoading products into cache...");

        // These products match the ones usually used in SearchUsingSQL
        Product[] products = new Product[]
        {
            new Product { ProductID = 1001, ProductName = "Chai", Category = "1", UnitPrice = 18, UnitsAvailable = 39 },
            new Product { ProductID = 1002, ProductName = "Chang", Category = "1", UnitPrice = 19, UnitsAvailable = 17 },
            new Product { ProductID = 1003, ProductName = "Aniseed Syrup", Category = "2", UnitPrice = 10, UnitsAvailable = 13 },
            new Product { ProductID = 1004, ProductName = "Chef Anton's Cajun", Category = "2", UnitPrice = 2, UnitsAvailable = 2 },
            new Product { ProductID = 1005, ProductName = "Chef Anton's Gumbo", Category = "2", UnitPrice = 21, UnitsAvailable = 0 },
            new Product { ProductID = 1006, ProductName = "Grandma's Boysenberry", Category = "3", UnitPrice = 25, UnitsAvailable = 120 },
            new Product { ProductID = 1007, ProductName = "Uncle Bob's Organic Dried Pears", Category = "7", UnitPrice = 30, UnitsAvailable = 15 },
            new Product { ProductID = 1008, ProductName = "Northwoods Cranberry Sauce", Category = "2", UnitPrice = 4, UnitsAvailable = 5 },
            new Product { ProductID = 1009, ProductName = "Mishi Kobe Niku", Category = "4", UnitPrice = 97, UnitsAvailable = 29 },
            new Product { ProductID = 1010, ProductName = "Ikura", Category = "4", UnitPrice = 31, UnitsAvailable = 4 }
        };

        foreach (var p in products)
        {
            string key = "Product:" + p.ProductID;
            cache?.Insert(key, p);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error loading cache: " + ex.Message);
    }
}


/// -------------------------------------------------------------------------------
/// <summary>
/// Method to execute LINQ 
/// </summary>
void RunQueries()
{
    Console.WriteLine("\nRunning various LINQ queries on cached data...");

    IQueryable<Product> products =null;

    // Fetching all products where UnitsAvailable < 5
    var lowStockProducts =
        from product in products
        where product.UnitsAvailable < 5
        select product;

    PrintQueryResults("Products with UnitsAvailable < 5", lowStockProducts);

    // Fetching all products where Category = '4'
    var cat4Products =
        from product in products
        where product.Category == "4"
        select product;

    PrintQueryResults("Products in Category 4", cat4Products);

    // Fetching all products where UnitsAvailable < 10 AND UnitPrice < 10
    var lowPriceProducts =
        from product in products
        where product.UnitsAvailable < 10 && product.UnitPrice < 10
        select product;

    PrintQueryResults("Products with UnitsAvailable < 10 and UnitPrice < 10", lowPriceProducts);
}


/// -------------------------------------------------------------------------------
/// <summary>
/// Method to print query results
/// </summary>
void PrintQueryResults(string description, IQueryable<Product> result)
{
    Console.WriteLine();
    Console.WriteLine("-----------------------------------------------");
    Console.WriteLine(description);
    Console.WriteLine("-----------------------------------------------");

    if (result != null && result.Any())
    {
        foreach (Product p in result)
            Console.WriteLine("ProductID: " + p.ProductID);
    }
    else
    {
        Console.WriteLine("No records found.");
    }

    Console.WriteLine();
}