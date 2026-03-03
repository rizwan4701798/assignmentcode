using Alachisoft.NCache.Client;
using Alachisoft.NCache.Sample.Data;
using System;
using System.Configuration;

using System.Data.SqlClient;

//string connStr = "Server=RIZWAN-FAROOQ\\SQLEXPRESS;Database=Northwind;Trusted_Connection=True;";

string connStr = "Server=RIZWAN-FAROOQ\\SQLEXPRESS; Database=Northwind; User Id=diyatech; Password=4Islamabad;";

SqlConnection conn = new SqlConnection(connStr);
conn.Open();
Console.WriteLine("Connected!");
Console.ReadLine();


string cacheName = "ctPartitionedReplicaCache";


var cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");

Customer customer = CreateNewCustomer();
string key = $"Customer:{customer.CustomerID}";

LockHandle lockHandle = new LockHandle();
TimeSpan timeSpan = TimeSpan.FromSeconds(1);

AddInCache(key, customer);

customer = cache.Get<Customer>(key, acquireLock: true, timeSpan, ref lockHandle);
Console.WriteLine($"Customer with key: {key} fetched from cache and locked via GET operation, lock id: {lockHandle.LockId}");

customer.ContactNo = "11983-4678";
Console.WriteLine("Customer contact number changed");

cache.Insert(key, new CacheItem(customer), lockHandle, releaseLock: true);
Console.WriteLine($"Customer with key: {key} updated in cache and unlocked via INSERT operation.");

bool isLocked = cache.Lock(key, timeSpan, out lockHandle);
Console.WriteLine($"Attempting to acquire lock on customer with key: {key} via explicit Lock operation.");

if (isLocked)
{
    Console.WriteLine($"Lock acquired via explicit Lock operation, updated lock id: {lockHandle.LockId}");
}
else
{
    Console.WriteLine("Unable to acquire lock as item is already locked.");
}

cache?.Unlock(key);
Console.WriteLine($"Customer with key: {key} unlocked via explicit Unlock operation.");

cache?.Remove(key);

cache?.Dispose();

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to connect to a running cache and return cache handle for it 
/// </summary>
/// <returns>Cache handle for the connected cache</returns>
ICache? GetCache()
{
    string? cacheName = ConfigurationManager.AppSettings["CacheName"];

    if (String.IsNullOrEmpty(cacheName))
    {
        Console.WriteLine("The CacheName cannot be null or empty.");
        return null;
    }

    ICache cache = CacheManager.GetCache(cacheName);

    Console.WriteLine(string.Format("Cache '{0}' is connected.", cache));
    return cache;
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to generate a new customer working as sample data
/// </summary>
/// <returns>Instance of Customer</returns>
Customer CreateNewCustomer()
{
    return new Customer
    {
        CustomerID = "DAVJO",
        ContactName = "David Jones",
        CompanyName = "Lonesome Pine Restaurant",
        ContactNo = "78495-1534",
        Address = "Silicon Valley, Santa Clara, California",
    };
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to add customer in the cache
/// </summary>
/// <param name="key">Key of the item to be added</param>
/// <param name="customer">Customer object to add in cache</param>
void AddInCache(string key, Customer customer)
{
    try
    {
        // Adding customer in cache
        cache?.Add(key, customer);
        Console.WriteLine($"\nCustomer with Key: {key} added in cache.");
    }
    catch (Exception ex)
    {
        Console.WriteLine("\nError occurred during Add operation: " + ex.Message);
    }
}