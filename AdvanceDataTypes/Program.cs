using Alachisoft.NCache.Client;
using Alachisoft.NCache.Client.DataTypes.Collections;
using Alachisoft.NCache.Client.DataTypes.Counter;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Sample.Data;
using Quartz.Util;
using System;
using System.Configuration;

string cacheName = "ctPartitionedReplicaCache";

var cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");


// Fetch config values for providers once and reuse globally
string readThruProvider = "readthru";
string writeThruProvider = "writethru";

//DemonstrateDictionary("London");

// cache.Clear(); // Clear cache to ensure clean state for demonstration

// 2. Define a unique cache key for the Dictionary
string dictionaryKey = "CustomersDictionary";


var item = cache.DataTypeManager.GetDictionary<string, Customer>(dictionaryKey);

foreach (var kvp in item)
{
    Console.WriteLine($"Key: {kvp.Key}, Value: {((Customer)kvp.Value).CompanyName}");
}

// Create dictionary of Product type
IDistributedDictionary<string, Customer> customerDictionary = cache.DataTypeManager.CreateDictionary<string, Customer>(dictionaryKey);


// DIRECT SERVER-SIDE MANIPULATION:
// The following operations execute directly on the cache server.
// The client does not need to download the entire dictionary to modify it.

// Add items directly to the server's dictionary
customerDictionary.Add("Cust001", new Customer { CompanyName = "John Doe", City = "New York" });
customerDictionary.Add("Cust002", new Customer { CompanyName = "Jane Smith", City = "London" });

// Update an existing item directly on the server
customerDictionary["Cust001"] = new Customer { CompanyName = "John Doe", City = "Boston" };

// Check for existence on the server without fetching the object
bool exists = customerDictionary.ContainsKey("Cust002");

// Remove an item directly from the server
customerDictionary.Remove("Cust002");

/// ------------------------------------------------------------------------------------------
/// <summary>
/// Method to demonstrate distributed counter for company customer count
/// </summary>
void DemonstrateCounter()
{
    Console.WriteLine("Demonstrating Distributed Counter...");

    // Obtaining counter instance from cache
    ICounter counter = cache.DataTypeManager.GetCounter(
        "North/South",
        new ReadThruOptions(ReadMode.ReadThru, readThruProvider)
    );

    // Displaying current counter value
    Console.WriteLine($"Current Counter Value: {counter.Value}");
    counter.Increment();
    Console.WriteLine($"Counter incremented. New Value: {counter.Value}\n");
}

/// ------------------------------------------------------------------------------------------
/// <summary>
/// Method to demonstrate distributed dictionary for customers of a city
/// </summary>
/// <param name="city">City name for which customers are to be fetched</param>
void DemonstrateDictionary(string city)
{
    Console.WriteLine($"Demonstrating Distributed Dictionary for city '{city}'...");

    // Obtaining distributed dictionary instance from cache
    var dict = cache.DataTypeManager.GetDictionary<string, object>(
        city,
        new ReadThruOptions(ReadMode.ReadThru, readThruProvider)
    );

    // Validating dictionary
    if (dict == null)
    {
        Console.WriteLine($"No customers found for city '{city}'.\n");
        return;
    }

    // Displaying retrieved customers
    Console.WriteLine($"Retrieved {dict.Count} customers from '{city}'.");
    foreach (var pair in dict)
        PrintCustomer((Customer)pair.Value);

    // Updating first record in dictionary using WriteThru
    Console.WriteLine("Updating first record using WriteThru...");
    foreach (var key in dict.Keys)
    {
        // Update the contact name of the customer
        var cust = (Customer)dict[key];
        cust.ContactName += " [Edited]";
        dict.WriteThruOptions = new WriteThruOptions(WriteMode.WriteThru, writeThruProvider);
        dict[key] = cust;
        break;
    }

    dict.Insert(dict);

    // Indicate completion
    Console.WriteLine("Dictionary updated successfully.\n");
    Console.ReadLine();
}

/// ------------------------------------------------------------------------------------------
/// <summary>
/// Method to demonstrate distributed list for customers of a country
/// </summary>
/// <param name="country">Country name for which customers are to be fetched</param>
void DemonstrateList(string country)
{
    Console.WriteLine($"Demonstrating Distributed List for '{country}'...");

    // Obtaining distributed list instance from cache
    var list = cache.DataTypeManager.GetList<object>(
        country,
        new ReadThruOptions(ReadMode.ReadThru, readThruProvider)
    );

    // Validating list
    if (list == null)
    {
        Console.WriteLine($"No customers found for '{country}'.\n");
        return;
    }

    // Displaying retrieved customers
    Console.WriteLine($"Retrieved {list.Count} customers from '{country}'.");
    foreach (Customer c in list)
        PrintCustomer(c);

    Console.WriteLine("Updating first record using WriteThru...");
    // Updating first record in list using WriteThru
    if (list.Count > 0)
    {
        // Updating the company name of the first customer
        list.WriteThruOptions = new WriteThruOptions(WriteMode.WriteThru, writeThruProvider);
        var first = (Customer)list[0];
        first.CompanyName += " [Updated]";
        list[0] = first;
    }

    Console.WriteLine("List updated successfully.\n");
}

/// ------------------------------------------------------------------------------------------
/// <summary>
/// Method to demonstrate distributed queue for customers
/// </summary>
void DemonstrateQueue()
{
    Console.WriteLine("Demonstrating Distributed Queue...");

    // Obtaining distributed queue instance from cache
    var queue = cache.DataTypeManager.GetQueue<object>(
        "CustomerQueue",
        new ReadThruOptions(ReadMode.ReadThru, readThruProvider)
    );

    // Validating queue
    if (queue == null)
    {
        Console.WriteLine("No queue data found.\n");
        return;
    }

    // Displaying retrieved customers
    Console.WriteLine($"Queue contains {queue.Count} customers.");
    foreach (Customer c in queue)
        PrintCustomer(c);

    // Enqueuing a new customer using WriteThru
    Console.WriteLine("Enqueuing new customer using WriteThru...");
    queue.WriteThruOptions = new WriteThruOptions(WriteMode.WriteThru, writeThruProvider);

    // Creating a new customer object
    Customer newCust = new Customer
    {
        CustomerID = "NEW01",
        ContactName = "Queue Demo Contact",
        CompanyName = "QueueCo",
        Country = "USA",
        City = "New York",
        Address = "123 Demo St",
        PostalCode = "10001",
        ContactNo = "111-222-3333",
        Fax = "111-222-3334"
    };

    // Enqueue the new customer
    queue.Enqueue(newCust);
    Console.WriteLine("Customer added to queue.\n");
}

/// ------------------------------------------------------------------------------------------
/// <summary>
/// Method to demonstrate distributed hash set for order IDs of a customer
/// </summary>
/// <param name="customer">Customer whose order IDs are to be fetched</param>
void DemonstrateHashSet(Customer? customer)
{
    // Validating customer object
    if (customer == null) return;

    Console.WriteLine("Demonstrating Distributed HashSet...");

    // Unique key for the customer's order ID set
    string setKey = $"OrdersSet:{customer.CustomerID}";

    // Remove existing set to demonstrate fresh ReadThru fetch
    cache?.Remove(setKey);

    // Obtaining distributed hash set instance from cache
    var hashSet = cache.DataTypeManager.GetHashSet<int>(
        setKey,
        new ReadThruOptions(ReadMode.ReadThru, readThruProvider)
    );

    // Validating hash set
    if (hashSet == null)
    {
        Console.WriteLine($"No order IDs found for customer '{customer.CustomerID}'.\n");
        return;
    }

    // Displaying retrieved order IDs
    Console.WriteLine($"Retrieved {hashSet.Count} order IDs for '{customer.CustomerID}':");
    foreach (int id in hashSet)
        Console.Write(id + "\t");
    Console.WriteLine("\n");
}

void PrintCustomer(Customer customer)
{
    // Validating customer object
    if (customer == null) return;

    // Helper function to handle null or empty strings
    static string Safe(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "N/A" : value;

    Console.WriteLine("---------------------------------------------");
    Console.WriteLine($"CustomerID : {Safe(customer.CustomerID)}");
    Console.WriteLine($"ContactName: {Safe(customer.ContactName)}");
    Console.WriteLine($"CompanyName: {Safe(customer.CompanyName)}");
    Console.WriteLine($"City       : {Safe(customer.City)}");
    Console.WriteLine($"Country    : {Safe(customer.Country)}");
    Console.WriteLine("---------------------------------------------\n");
}
