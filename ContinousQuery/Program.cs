
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Config.Dom;
using Alachisoft.NCache.Runtime.Events;
using Alachisoft.NCache.Sample.Data;
using System.Collections;

string cacheName = "ctPartitionedReplicaCache";
ICache cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");

string query = "SELECT Alachisoft.NCache.Sample.Data.Customer WHERE this.Country = ?";

var queryCommand = new QueryCommand(query);
queryCommand.Parameters.Add("Country", "USA");

Customer customer = CreateNewCustomer();
string key = GetKey(customer);

AddObjectToCache(key, customer);


ContinuousQuery continuousQuery = new ContinuousQuery(queryCommand);

continuousQuery.RegisterNotification(new QueryDataNotificationCallback(QueryDataModified), EventType.ItemAdded, EventDataFilter.None);

continuousQuery.RegisterNotification(new QueryDataNotificationCallback(QueryDataModified), EventType.ItemUpdated, EventDataFilter.DataWithMetadata);

continuousQuery.RegisterNotification(new QueryDataNotificationCallback(QueryDataModified), EventType.ItemRemoved, EventDataFilter.None);

cache.MessagingService.RegisterCQ(continuousQuery);

Console.WriteLine("\nContinuous Query is registered.");

UpdateObjectInCache(key, customer);

DeleteObjectFromCache(key);

Console.ReadLine();


void DeleteObjectFromCache(string key)
{
    cache.Remove(key);

    Console.WriteLine("\nObject is deleted from cache.");

    Thread.Sleep(1000);
}


void UpdateObjectInCache(string key, Customer customer)
{
    customer.CompanyName = "Gourmet Lanchonetes";

    cache.Insert(key, customer);

    Console.WriteLine("\nItem is updated in cache.");

    Thread.Sleep(1000);
}
void QueryDataModified(string @string, CQEventArg cQEventArg)
{
    Console.WriteLine("\nContinuous Query data modification event is received from cache.");

    switch (cQEventArg.EventType)
    {
        case EventType.ItemAdded:
            Console.WriteLine(@string + " is added to cache.");
            break;

        case EventType.ItemRemoved:
            Console.WriteLine(@string + " is removed from cache.");
            break;

        case EventType.ItemUpdated:
            Console.WriteLine(@string + " is updated in cache.");
            if (cQEventArg.Item != null)
            {
                PrintCustomerDetails(cQEventArg.Item.GetValue<Customer>());
            }
            break;

        default:
            break;
    }
}

void PrintCustomerDetails(Customer customer)
{
    Console.WriteLine();
    Console.WriteLine("Customer Details are as follows: ");
    Console.WriteLine("ContactName: " + customer.ContactName);
    Console.WriteLine("CompanyName: " + customer.CompanyName);
    Console.WriteLine("Contact No: " + customer.ContactNo);
    Console.WriteLine("Address: " + customer.Address);
    Console.WriteLine("Country: " + customer.Country);
    Console.WriteLine();
}

void AddObjectToCache(string key, Customer customer)
{
    cache.Insert(key, customer);
    Console.WriteLine("\nItem is added to cache.");
}

string GetKey(Customer customer)
{
    return string.Format("Customer:{0}", customer.CustomerID);
}


Customer CreateNewCustomer()
{
    return new Customer
    {
        CustomerID = "JONMA",
        ContactName = "John Mathew",
        CompanyName = "Lonesome Pine Restaurant",
        ContactNo = "25564-4546",
        Address = "92-A Barnes Road, WA, Ct.",
        Country = "USA"
    };
}

