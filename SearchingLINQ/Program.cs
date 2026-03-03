using Alachisoft.NCache.Client;
using Alachisoft.NCache.Sample.Data;
using System.Collections;

string cacheName = "ctPartitionedReplicaCache";

var cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");
Console.WriteLine("Hello, World!");
