using Alachisoft.NCache.Client;
using Alachisoft.NCache.Client.DataTypes.Collections;
using Alachisoft.NCache.Client.DataTypes.Counter;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Sample.Data;
using Microsoft.SqlServer.Server; // Make sure this is present

public partial class StoredProcedures
{
    [SqlProcedure] // This attribute is defined in Microsoft.SqlServer.Server
    public static void RemoveOnUpdate(string cacheName, string key)
    {

        // Connect to the cache
        ICache cache = CacheManager.GetCache(cacheName);

        // Remove specified item
        cache.Clear();

        // Dispose the cache
        cache.Dispose();
    }
}
