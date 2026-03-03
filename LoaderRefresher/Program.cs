using Alachisoft.NCache.Client;

string cacheName = "ctPartitionedReplicaCache";

var cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");
