
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Licensing.DOM;
using Alachisoft.NCache.Runtime.Dependencies;
using Alachisoft.NCache.Sample.Data;

string cacheName = "ctPartitionedReplicaCache";

ICache cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");
cache.Clear();

//string connStr = "Server=RIZWAN-FAROOQ\\SQLEXPRESS; Database=Northwind; User Id=diyatech; Password=4Islamabad;";

//string connStr = "Provider=MSOLEDBSQL;Server=RIZWAN-FAROOQ\\SQLEXPRESS;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;";


//string connStr = "Provider=MSOLEDBSQL;Data Source=RIZWAN-FAROOQ\\SQLEXPRESS;Initial Catalog=Northwind;User Id=diyatech;Password=4Islamabad;";


string connStr = @"Provider=SQLOLEDB;Data Source=RIZWAN-FAROOQ\SQLEXPRESS;Database=Northwind;User ID=diyatech;Password=4Islamabad;";




if (String.IsNullOrEmpty(connStr))
{
    Console.WriteLine("The connection string cannot be null or empty.");
    return;
}

string key = "1:dbo.Products";
CacheDependency dependency = DBDependencyFactory.CreateOleDbCacheDependency(connStr, key);
var cacheItem = new CacheItem(key);
cacheItem.Dependency = dependency;
cacheItem.Priority = Alachisoft.NCache.Runtime.CacheItemPriority.Low;
cache.Insert(key, cacheItem);

var item = cache.GetCacheItem(key);

Console.WriteLine("Products added in the cache with OLEDB cache dependency.");


if (cache.Contains("1:dbo.Products"))
{
    Console.WriteLine("Database dependency did not work as expected. " + "Check your connection string and sql command syntax.");
}
else
{
    Console.WriteLine("1:dbo.Products removed due to OLE DB dependency.");
}

Console.ReadLine();