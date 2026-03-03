using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Runtime.Events;
using Alachisoft.NCache.Sample.Data;
using System.Collections.Generic;
using System.Linq;

string cacheName = "ctPartitionedReplicaCache";

ICache cache = CacheManager.GetCache(cacheName);

cache.Insert("test", "test");


//Product product = new Product { ProductID = 3, ProductName = "Laptop", Category = "Electronics", UnitPrice = 500, UnitsInStock = 10 };
//string key = $"Product:{product.ProductID}";

//Product product1 = new Product { ProductID = 4, ProductName = "Laptop", Category = "Electronics", UnitPrice = 500, UnitsInStock = 10 };
//string key1 = $"Product:{product1.ProductID}";


//var keys = new List<string>
//{
//    key,
//    key1
//};


////RegisterCacheNotificationsForAllOperations();

//cache?.Remove(key);
//cache?.Add(key, product);

//cache?.Remove(key1);
//cache?.Add(key1, product1);


//RegisterItemsEvents(keys);

//product.UnitsInStock = 10;
//cache?.Insert(key, product);

//product1.UnitsInStock = 30;
//cache?.Insert(key1, product1);

//cache?.Remove(key1);

//Task.Delay(5000).Wait();

//cache?.Remove(key1);






cache.NotificationService.CacheCleared -= OnCacheCleared;
cache.NotificationService.CacheCleared -= OnCacheCleared;
cache.NotificationService.CacheCleared -= OnCacheCleared;
cache.NotificationService.CacheCleared -= OnCacheCleared;


cache.NotificationService.CacheCleared += OnCacheCleared;
Console.WriteLine("cache clear event registered successfully");

void OnCacheCleared()
{
    Console.WriteLine("Cache has been cleared123.");
}

var cachestoppedCallback = new CacheStoppedCallback(OnCacheStopped);
cache.NotificationService.CacheStopped += cachestoppedCallback;
Console.WriteLine("cache stopped event registered successfully");

void OnCacheStopped(string cacheId)
{
    Console.WriteLine("cache stopped");
}

var memberLeavecallback = new MemberLeftCallback(OnMemberLeft);

cache.NotificationService.MemberLeft += OnMemberLeft;
Console.WriteLine("member left event registered successfully");

void OnMemberLeft(NodeInfo nodeInfo)
{
    Console.WriteLine("A member has left the cache cluster.");
}

var memberJoinedcallback = new MemberJoinedCallback(OnMemberJoin);

cache.NotificationService.MemberJoined += memberJoinedcallback;
Console.WriteLine("member joined event registered successfully");

void OnMemberJoin(NodeInfo nodeInfo)
{
    Console.WriteLine("A member has joined the cache cluster.");
}

cache.Clear();





var clientactivityevent =  new CacheClientConnectivityChangedCallback(OnCacheClientConnectivityChanged);
Console.WriteLine("client connectivity event registered successfully");

cache.NotificationService.CacheClientConnectivityChanged += clientactivityevent;

void OnCacheClientConnectivityChanged(string cacheId, ClientInfo client)
{
    Console.WriteLine($"Cache client connectivity changed.");
}

Console.ReadLine();




//cache.NotificationService.CacheStopped += (cacheName) =>
//{
//    Console.WriteLine($"Cache '{cacheName}' has been stopped.");
//};






//cache.NotificationService.CacheClientConnectivityChanged += new CacheClientConnectivityChangedCallback(OnCacheClientConnectivityChanged);

//void OnCacheClientConnectivityChanged(string cacheId, ClientInfo client)
//{
//    Console.WriteLine($"Cache client connectivity changed.");
//}


//void OnMemberJoined(NodeInfo nodeInfo)
//{
//    Console.WriteLine("A new member has joined the cache cluster.");
//}

//product.UnitPrice = 700;
//cache?.Insert(key, product);

//Task.Delay(5000).Wait();

//cache?.Remove(key);

//Task.Delay(5000).Wait();

CacheEventDescriptor RegisterCacheEvents()
{
    CacheEventDescriptor eventDescriptor = cache.MessagingService.RegisterCacheNotification(new CacheDataNotificationCallback(CacheDataModified),
                                           EventType.ItemAdded | EventType.ItemRemoved | EventType.ItemUpdated,
                                           EventDataFilter.Metadata);

    Console.WriteLine("Cache Notification " + ((eventDescriptor.IsRegistered) ? "Registered successfully" : "Not Registered"));

    return eventDescriptor;
}


void RegisterItemEvents(string key)
{
 
    CacheDataNotificationCallback notificationCallback = new CacheDataNotificationCallback(KeyNotificationMethod);

    cache.MessagingService.RegisterCacheNotification(key, notificationCallback,
        EventType.ItemRemoved | EventType.ItemUpdated, EventDataFilter.None);
    Console.WriteLine("Event Register for Key:{0}", key);
}

void RegisterItemsEvents(IEnumerable<string> keys)
{

    CacheDataNotificationCallback notificationCallback = new CacheDataNotificationCallback(KeyNotificationMethod);

    cache.MessagingService.RegisterCacheNotification(keys, notificationCallback,
        EventType.ItemRemoved | EventType.ItemUpdated, EventDataFilter.None);
    Console.WriteLine("Event Register for Key:{0}", keys.First());
}

void RegisterCacheNotificationsForAllOperations()
{
    var dataNotificationCallback = new CacheDataNotificationCallback(OnCacheDataModification);

    CacheEventDescriptor eventDescriptor = cache.MessagingService.RegisterCacheNotification(dataNotificationCallback, EventType.ItemAdded | EventType.ItemUpdated | EventType.ItemRemoved, EventDataFilter.DataWithMetadata);

    if (eventDescriptor.IsRegistered)
    {
        Console.WriteLine("Cache level notifications registered successfully");
    }
}

 void OnCacheDataModification(string key, CacheEventArg args)
{
    switch (args.EventType)
    {
        case EventType.ItemAdded:
            Console.WriteLine($"Item with Key '{key}' has been added to cache '{args.CacheName}'");
            break;

        case EventType.ItemUpdated:
            Console.WriteLine($"Item with Key '{key}' has been updated in the cache '{args.CacheName}'");

            if (args.Item != null)
            {
                Product updatedProduct = args.Item.GetValue<Product>();
                if(updatedProduct != null)
                    Console.WriteLine($"Updated Item is a Product having name '{updatedProduct.ProductName}', price '{updatedProduct.UnitPrice}', and quantity '{updatedProduct.QuantityPerUnit}'");
            }
            break;

        case EventType.ItemRemoved:
            Console.WriteLine($"Item with Key '{key}' has been removed from the cache '{args.CacheName}'");
            break;
    }
}


void UnRegisterCacheEvents(CacheEventDescriptor eventDescriptor)
{
    cache.MessagingService.UnRegisterCacheNotification(eventDescriptor);

    Console.WriteLine("Cache-level Notification " + "Unregistered successfully");
}


void UnRegisterItemEvents(string key, EventType eventType)
{
   
    cache.MessagingService.UnRegisterCacheNotification(key, new CacheDataNotificationCallback(KeyNotificationMethod), eventType);


    Console.WriteLine($"Item-level notification for event '{eventType}' on key '{key}' unregistered successfully.");
}


void CacheDataModified(string key, CacheEventArg cacheEventArgs)
{

    string eventText = string.Empty;


    switch (cacheEventArgs.EventType)
    {
        case EventType.ItemAdded: eventText = "added"; break;
        case EventType.ItemUpdated: eventText = "updated"; break;
        case EventType.ItemRemoved: eventText = "removed"; break;
    }

   
    Console.WriteLine($"Cache level notification: Item with key '{key}' was {eventText} from the cache.");
}

void KeyNotificationMethod(string key, CacheEventArg cacheEventArgs)
{
    switch (cacheEventArgs.EventType)
    {

        case EventType.ItemRemoved:
            Console.WriteLine("Key: " + key + " is removed from the cache");
            break;
        case EventType.ItemUpdated:
            Console.WriteLine("Key: " + key + " is updated in the cache");
            break;
    }
}

