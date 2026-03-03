using Alachisoft.NCache.Client;
using Alachisoft.NCache.Sample.Data;

string cacheName = "demoCache";
var options = new CacheConnectionOptions();
options.UserCredentials = new Credentials("test", "test12");

var cache = CacheManager.GetCache(cacheName, options);
Console.WriteLine("Cache connected successfully.");


Customer customer = CreateNewCustomer();
string key = GetKey(customer);

CacheItemVersion itemVersion = AddToCache(key, customer);

CacheItemVersion latestItemVersion = UpdateInCache(key, customer, itemVersion);

GetItemWithVersion(key, itemVersion);

GetItemWithVersion(key, latestItemVersion);

RemoveWithVersion(key, latestItemVersion);

cache?.Dispose();

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to generate instance of Customer to be used in this sample
/// </summary>
/// <returns>Instance of Customer</returns>
Customer CreateNewCustomer()
{
    // Creating an instance of Customer and populating data
    Customer customer = new Customer
    {
        CustomerID = "SCOPR",
        ContactName = "Scott Prince",
        CompanyName = "Lonesome Pine Restaurant",
        ContactNo = "25632-5646",
        Address = "95-A Barnes Road Wallingford, CT",
    };

    // Returning customer instance
    return customer;
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to generate a string key for specified customer
/// </summary>
/// <param name="customer">Instance of Customer to generate a key</param>
/// <returns>Key for the specified customer</returns>
string GetKey(Customer customer)
{
    return string.Format("Customer:{0}", customer.CustomerID);
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to add object in the cache and return cache item version
/// </summary>
/// <param name="key">Key to be added in cache</param>
/// <param name="customer">Instance of Customer that will be inserted in the cache</param>
/// <returns>Cache item version</returns>
CacheItemVersion AddToCache(string key, Customer customer)
{
    // Adding item in cache
    CacheItemVersion cacheItemVersion = cache.Add(key, customer);

    // Printing output on console
    Console.WriteLine("Item is added to cache.");

    // Returning cache item version
    return cacheItemVersion;
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to update object in the cache if cache item version matches 
/// </summary>
/// <param name="key">Key to be updated in cache</param>
/// <param name="customer">Instance of Customer that will be updated in the cache</param>
/// <param name="currentVersion">Instance of CacheItemVersion to verify item is updated in cache</param>
/// <returns>Updated cache item version</returns>
CacheItemVersion UpdateInCache(string key, Customer customer, CacheItemVersion currentVersion)
{
    // Changing the customer details
    customer.CompanyName = "Gourmet Lanchonettes";

    // Creating a CacheItem from customer instance and assigning current Item Version
    CacheItem cacheItem = new CacheItem(customer);
    cacheItem.Version = currentVersion;

    // Updating item in cache if current version matches with the version in cache
    CacheItemVersion newVersion = cache.Insert(key, cacheItem);

    // Checking if item version has changed
    if (currentVersion.Version != newVersion.Version)
    {
        // Printing output on console
        Console.WriteLine("Item has changed since last time it was fetched.");
    }

    // Returning updated cache item version
    return newVersion;
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to fetch and display object from cache if the provided cache item version matches latest in cache
/// </summary>
/// <param name="key">Key of item</param>
/// <param name="version">Instance of CacheItemVersion</param>
void GetItemWithVersion(string key, CacheItemVersion version)
{
    // Fetching item from cache if cache item version is newer than provided version
    Customer customer = cache.GetIfNewer<Customer>(key, ref version);

    // Checking if item is null
    if (customer == null)
    {
        // This means item version provided is the latest in cache
        Console.WriteLine("Specified item version is latest.");
    }
    else
    {
        // This means item version provided is obsolete and item is fetched from cache
        Console.WriteLine("Specified item version is obsolete. Fetched item from cache:");
        PrintCustomerDetails(customer);
    }
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to delete an object in the cache using cache item version
/// </summary>
/// <param name="key"> String key to be removed from cache</param>
/// <param name="cacheItemVersion"> Instance of CacheItemVersion to remove item from cache if item version is same in cache</param>
void RemoveWithVersion(string key, CacheItemVersion cacheItemVersion)
{
    // Removing object from cache if cache item version matches in cache
    cache?.Remove(key, null, cacheItemVersion);

    // Printing output on console
    Console.WriteLine("Customer is removed from cache.");
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to print details of customer type
/// </summary>
/// <param name="customer">Customer instance whose attributes are to be printed</param>
void PrintCustomerDetails(Customer customer)
{
    Console.WriteLine("Customer Details are as follows: ");
    Console.WriteLine("ContactName: " + customer.ContactName);
    Console.WriteLine("CompanyName: " + customer.CompanyName);
    Console.WriteLine("Contact No: " + customer.ContactNo);
    Console.WriteLine("Address: " + customer.Address);
    Console.WriteLine();
}