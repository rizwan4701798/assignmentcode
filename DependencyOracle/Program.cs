
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.Dependencies;


string cacheName = "ctPartitionedReplicaCache";


ICache cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");


string connectionString = "oracle connection string";
string commandText = "SELECT PRODUCTID, rowId, PRODUCTNAME FROM PRODUCTS WHERE PRODUCTID = 1";

CacheDependency oracleDependency = new OracleCacheDependency(connectionString, commandText);

CacheItem cacheItem = new CacheItem("OracleDependentValue");
cacheItem.Dependency = oracleDependency;

string key = "Item:1";
cache.Add(key, cacheItem);

if (cache.Contains(key))
{
    Console.WriteLine("Oracle dependency did not work as expected. " + "Check your connection string and sql command syntax.");
}
else
{
    Console.WriteLine("Item:1 removed due to oracle dependency.");
}