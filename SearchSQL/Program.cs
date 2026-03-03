// See https://aka.ms/new-console-template for more information
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Sample.Data;

string cacheName = "ctPartitionedReplicaCache";


ICache cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");

AddSampleData();
string query = "SELECT $Value$ FROM Alachisoft.NCache.Sample.Data.Product WHERE Warranty = ?";
bool warranty = true;
QueryCommand queryCommand = new QueryCommand(query);
queryCommand.Parameters.Add("Warranty", warranty);

using ICacheReader reader = cache!.SearchService.ExecuteReader(queryCommand);

int count = 0;

while (reader.Read())
{
    Product product = reader.GetValue<Product>(1);
    PrintProductDetails(product);
    count++;
}

Console.WriteLine($"{count} cache items fetched using query on Named Tags.\n");

string query1 = "SELECT $Value$ FROM Alachisoft.NCache.Sample.Data.Product WHERE UnitPrice > ?";

// Creating query command and setting parameter
QueryCommand queryCommand1 = new QueryCommand(query1);
queryCommand.Parameters.Add("UnitPrice", 100);

// Executing query
using ICacheReader reader1 = cache!.SearchService.ExecuteReader(queryCommand);

int count1 = 0;

// Iterating over the results and displaying each product
while (reader.Read())
{
    Product product = reader.GetValue<Product>(1);
    PrintProductDetails(product);
    count1++;
}

// Printing query summary
Console.WriteLine($"{count} cache items fetched using query on indexed attribute (UnitPrice).\n");

QuerySelectedFields(100);

Console.ReadLine();

void AddSampleData()
{
    var laptop = new Product { ProductID = 13001, ProductName = "Laptop", UnitPrice = 2000, Category = "Electronics" };
    var kindle = new Product { ProductID = 13002, ProductName = "Kindle", UnitPrice = 1000, Category = "Electronics" };
    var book = new Product { ProductID = 13003, ProductName = "Book", UnitPrice = 100, Category = "Stationery" };
    var smartPhone = new Product { ProductID = 13004, ProductName = "Smart Phone", UnitPrice = 1000, Category = "Electronics" };
    var mobilePhone = new Product { ProductID = 13005, ProductName = "Mobile Phone", UnitPrice = 200, Category = "Electronics" };

    var laptopCacheItem = new CacheItem(laptop) { Tags = new[] { new Tag("Technology"), new Tag("Gadgets") }, NamedTags = new NamedTagsDictionary() };
    var kindleCacheItem = new CacheItem(kindle) { Tags = new[] { new Tag("Technology"), new Tag("Reading") }, NamedTags = new NamedTagsDictionary() };
    var bookCacheItem = new CacheItem(book) { Tags = new[] { new Tag("Education"), new Tag("Reading") }, NamedTags = new NamedTagsDictionary() };
    var smartPhoneCacheItem = new CacheItem(smartPhone) { Tags = new[] { new Tag("Technology"), new Tag("Communication") }, NamedTags = new NamedTagsDictionary() };
    var mobilePhoneCacheItem = new CacheItem(mobilePhone) { Tags = new[] { new Tag("Technology"), new Tag("Communication") }, NamedTags = new NamedTagsDictionary() };

    laptopCacheItem.NamedTags.Add("Discount", 20);
    laptopCacheItem.NamedTags.Add("Warranty", true);
    bookCacheItem.NamedTags.Add("Discount", 10);
    bookCacheItem.NamedTags.Add("Warranty", false);
    kindleCacheItem.NamedTags.Add("Discount", 15);
    kindleCacheItem.NamedTags.Add("Warranty", false);
    smartPhoneCacheItem.NamedTags.Add("Discount", 25);
    smartPhoneCacheItem.NamedTags.Add("Warranty", true);
    mobilePhoneCacheItem.NamedTags.Add("Discount", 5);
    mobilePhoneCacheItem.NamedTags.Add("Warranty", true);

    var products = new Dictionary<string, CacheItem>
      {
          { $"Product:{laptop.ProductID}", laptopCacheItem },
          { $"Product:{kindle.ProductID}", kindleCacheItem },
          { $"Product:{book.ProductID}", bookCacheItem },
          { $"Product:{smartPhone.ProductID}", smartPhoneCacheItem },
          { $"Product:{mobilePhone.ProductID}", mobilePhoneCacheItem }
      };

    Console.WriteLine("Adding products to the cache with tags...");
    cache?.InsertBulk(products);

    var productValues = products.Values.Select(cacheItem => cacheItem.GetValue<Product>());
    PrintProducts(productValues);
}

void PrintProducts(IEnumerable<Product> products)
{
    foreach (var product in products)
    {
        PrintProductDetails(product);
    }
}

void PrintProductDetails(Product product)
{
    Console.WriteLine("Id:        " + product.ProductID);
    Console.WriteLine("Name:      " + product.ProductName);
    Console.WriteLine("Class:     " + product.ClassName);
    Console.WriteLine("Category:  " + product.Category);
    Console.WriteLine("UnitPrice: " + product.UnitPrice);
    Console.WriteLine();
}

void QuerySelectedFields(decimal unitPrice)
{
    string query = "SELECT ProductName, Category FROM Alachisoft.NCache.Sample.Data.Product WHERE UnitPrice > ?";

    QueryCommand queryCommand = new QueryCommand(query);
    queryCommand.Parameters.Add("UnitPrice", unitPrice);

    using ICacheReader reader = cache!.SearchService.ExecuteReader(queryCommand);

    int count = 0;

    while (reader.Read())
    {
        Console.WriteLine("Name:     " + reader.GetValue<string>("ProductName"));
        Console.WriteLine("Category: " + reader.GetValue<string>("Category"));
        Console.WriteLine();
        count++;
    }

    Console.WriteLine($"{count} cache items fetched using projection query.\n");
}
