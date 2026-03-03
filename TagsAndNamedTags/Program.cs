// See https://aka.ms/new-console-template for more information
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Sample.Data;

string cacheName = "ctPartitionedReplicaCache";

ICache cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");


// Creating sample products for tags demonstration
var laptop = new Product { ProductID = 12001, ProductName = "Laptop", Category = "Electronics" };
var book = new Product { ProductID = 12003, ProductName = "Book", Category = "Stationery" };
var kindle = new Product { ProductID = 12002, ProductName = "Kindle", Category = "Electronics" };
var smartPhone = new Product { ProductID = 12004, ProductName = "Smart Phone", Category = "Electronics" };
var mobilePhone = new Product { ProductID = 12005, ProductName = "Mobile Phone", Category = "Electronics" };

// Adding tags to sample products
var laptopCacheItem = new CacheItem(laptop) { Tags = new[] { new Tag("Technology"), new Tag("Gadgets") }, NamedTags = new NamedTagsDictionary() };
var bookCacheItem = new CacheItem(book) { Tags = new[] { new Tag("Education"), new Tag("Reading") }, NamedTags = new NamedTagsDictionary() };
var kindleCacheItem = new CacheItem(kindle) { Tags = new[] { new Tag("Technology"), new Tag("Reading") }, NamedTags = new NamedTagsDictionary() };
var smartPhoneCacheItem = new CacheItem(smartPhone) { Tags = new[] { new Tag("Technology"), new Tag("Communication") }, NamedTags = new NamedTagsDictionary() };
var mobilePhoneCacheItem = new CacheItem(mobilePhone) { Tags = new[] { new Tag("Technology"), new Tag("Communication") }, NamedTags = new NamedTagsDictionary() };

// Creating the products dictionary
var products = new Dictionary<string, CacheItem>
 {
     { $"Product:{laptop.ProductID}", laptopCacheItem },
     { $"Product:{book.ProductID}", bookCacheItem },
     { $"Product:{kindle.ProductID}", kindleCacheItem },
     { $"Product:{smartPhone.ProductID}", smartPhoneCacheItem },
     { $"Product:{mobilePhone.ProductID}", mobilePhoneCacheItem },
 };

cache?.InsertBulk(products);
Console.WriteLine("Products added in the cache with Tags successfully.\n");

IDictionary<string, Product> technologyItems = cache.SearchService.GetByTag<Product>(new Tag("Technology"));
Console.WriteLine("Fetch Items from the cache by Tag \"Technology\"");
PrintProductDetails(technologyItems);

ICollection<string> keysByTag = cache.SearchService.GetKeysByTag(new Tag("Gadgets"));
Console.WriteLine("Fetch Keys from the cache by Tag \"Gadgets\"");
PrintKeys(keysByTag);

Tag[] tags = new[] { new Tag("Technology"), new Tag("Reading") };

IDictionary<string, Product> productsByAnyTag = cache.SearchService.GetByTags<Product>(tags, TagSearchOptions.ByAnyTag);
Console.WriteLine("Fetch Items from the cache by \"Technology\" or \"Reading\"\n");
PrintProductDetails(productsByAnyTag);

cache.SearchService.RemoveByTags(tags, TagSearchOptions.ByAllTags);
Console.WriteLine("Removed Items by Tags \"Technology\" and \"Reading\"\n");



var imgSunset = new CacheItem("001_sunset.jpg");
var imgBeach = new CacheItem("002_beach.jpg");
var imgMountain = new CacheItem("003_mountain.jpg");
var imgNight = new CacheItem("004_night.jpg");
var imgForest = new CacheItem("005_forest.jpg");

imgSunset.NamedTags = new NamedTagsDictionary();
imgSunset.NamedTags.Add("Resolution", "1080p");
imgSunset.NamedTags.Add("SizeMB", 2.3);
imgBeach.NamedTags = new NamedTagsDictionary();
imgBeach.NamedTags.Add("Resolution", "4K");
imgBeach.NamedTags.Add("SizeMB", 5.1);
imgMountain.NamedTags = new NamedTagsDictionary();
imgMountain.NamedTags.Add("Resolution", "720p");
imgMountain.NamedTags.Add("SizeMB", 1.8);
imgNight.NamedTags = new NamedTagsDictionary();
imgNight.NamedTags.Add("Resolution", "4K");
imgNight.NamedTags.Add("SizeMB", 4.7);
imgForest.NamedTags = new NamedTagsDictionary();
imgForest.NamedTags.Add("Resolution", "1080p");
imgForest.NamedTags.Add("SizeMB", 3.0);
imgForest.NamedTags.Add("ColorProfile", "sRGB");

var images = new Dictionary<string, CacheItem>
{
    { "Image:001", imgSunset },
    { "Image:002", imgBeach },
    { "Image:003", imgMountain },
    { "Image:004", imgNight },
    { "Image:005", imgForest }
};

// Adding images in cache with NamedTags. 
cache.AddBulk(images);
Console.WriteLine("Images added in cache with NamedTags");

// Fetching and printing images having at least 5MB size
PrintImagesWithMinSize(5.0);

// Removing NamedTag "ColorProfile" from imgForest cache item and updating the item in cache
imgForest.NamedTags.Remove("ColorProfile");
cache.Insert($"Image:005", imgForest);

// Deleting cached images with NamedTag "Resolution" set as "720p"
DeleteImagesWithLowRes();

cache.RemoveBulk(products.Keys);
cache.RemoveBulk(images.Keys);

cache?.Dispose();



/// ------------------------------------------------------------------------------
/// <summary>
/// Method to print product dictionary to console
/// </summary>
/// <param name="items">Dictionary of cache keys and their corresponding Product objects</param>
void PrintProductDetails(IEnumerable<KeyValuePair<string, Product>> items)
{
    if (items != null && items.Any())
    {
        Console.WriteLine("ProductID, Name, Category");
        foreach (var cacheItem in items)
        {
            var product = cacheItem.Value;
            Console.WriteLine($"- {product.ProductID}, {product.ProductName}, {product.Category}");
        }
    }
    else
    {
        Console.WriteLine("No products found...");
    }
    Console.WriteLine();
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to print list of keys on console
/// </summary>
/// <param name="keys">Collection of keys</param>
void PrintKeys(ICollection<string> keys)
{
    if (keys != null && keys.Any())
    {
        Console.WriteLine("Keys:");
        foreach (var key in keys)
        {
            Console.WriteLine($"- {key}");
        }
    }
    else
    {
        Console.WriteLine("No keys found...");
    }
    Console.WriteLine();
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to print cache images having NamedTag "SizeMB" with minimum provided value
/// </summary>
/// <param name="SizeMB">The minimum size to filter images</param>
void PrintImagesWithMinSize(double SizeMB)
{
    string query = "SELECT $VALUE$ FROM $Text$ WHERE SizeMB >= ?";
    QueryCommand sizeQuery = new QueryCommand(query);

    sizeQuery.Parameters.Add("SizeMB", SizeMB);

    Console.WriteLine($"Fetching the images having minimum {SizeMB}MB size...");
    ICacheReader result = cache.SearchService.ExecuteReader(sizeQuery, true);

    if (!result.IsClosed)
    {
        while (result.Read())
        {
            Console.WriteLine($"- Image: {result.GetValue<string>("$VALUE$")}");
        }
    }
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to remove images from cache having NamedTag "Resolution" value set to "720p"
/// </summary>
void DeleteImagesWithLowRes()
{
    string query = "DELETE FROM $Text$ WHERE Resolution = ?";
    var deleteQuery = new QueryCommand(query);

    deleteQuery.Parameters.Add("Resolution", "720p");

    Console.WriteLine($"Removing the images having Resolution set as 720p...");
    int rowsRemoved = cache.SearchService.ExecuteNonQuery(deleteQuery);

    if (rowsRemoved == 0)
        Console.WriteLine("No images removed");
    else
        Console.WriteLine($"Removed {rowsRemoved} image(s) that have resolution set to 720p.");
}
