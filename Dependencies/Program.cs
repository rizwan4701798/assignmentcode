
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Config.Dom;
using Alachisoft.NCache.Runtime.Dependencies;
using System;

string cacheName = "ctPartitionedReplicaCache";


ICache cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");
cache.Clear();

cache.Add("KeyItem1", "This is item 1");

CacheItem cacheItem1 = new CacheItem("This is item 2");
var dependency = new KeyDependency("KeyItem1");
cacheItem1.Dependency = dependency;

cache.Add("KeyItem2", cacheItem1);

cache.Remove("KeyItem1");

var value = cache.Get<string>("KeyItem2");

if (value == null)
{
    Console.WriteLine("Dependent item is successfully removed from cache.");
}
else
{
    Console.WriteLine("Error while removing the dependent items from cache.");
}

cache.Add("KeyItem2", "This is item 2");
CacheItem cacheItem3 = new CacheItem("This is item 3");
var dependency2 = new KeyDependency( ["KeyItem1", "KeyItem2"]);
cacheItem3.Dependency = dependency2;


cache.Add("KeyItem3", cacheItem3);

cache.Insert("KeyItem2", "This is item 2 updated");

value = cache.Get<string>("KeyItem3");

if (value == null)
{
   Console.WriteLine("Dependent item is successfully removed from cache.");
}
else
{
    Console.WriteLine("Error while removing the dependent items from cache.");
}