
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Config.Dom;
using Alachisoft.NCache.Runtime.Dependencies;
using Alachisoft.NCache.Sample.Data;
using System;

string cacheName = "ctPartitionedReplicaCache";

ICache cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");

string dependecyfile = @"D:\test.txt";

var product = new Product { ProductID = 1, ProductName = "Laptop", Category = "Electronics", UnitPrice = 1200.00m };


CacheItem cacheItem = new CacheItem(product);
var dependency = new FileDependency(dependecyfile);
cacheItem.Dependency = dependency;


cache.Add("key123", cacheItem);

Console.WriteLine("\nItem 'Product:52' added to cache with file dependency. ");


//ModifyDependencyFile(dependecyfile);


object item = cache.Get<Product>("key123");
if (item == null)
{
    Console.WriteLine("Item has been removed due to file dependency.");
}
else
{
    Console.WriteLine("File based dependency did not work. Dependency file located at " + dependecyfile + " might be missing or file not changed within the given interval.");
}


void ModifyDependencyFile(string path)
{
    using (System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(path, true))
    {
        streamWriter.WriteLine(string.Format("\n{0}\tFile is modifed. ", DateTime.Now));
    }

    Console.WriteLine(string.Format("File '{0}' is modified programmatically.", path));
}
