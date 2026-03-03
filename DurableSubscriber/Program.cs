
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Runtime.Caching.Messaging;
using Alachisoft.NCache.Runtime.Exceptions;


string cacheName = "ctPartitionedReplicaCache";


var cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");

string electronicsTopic = "ElectronicsOrders";
string garmentsTopic = "GarmentsOrders";

string electronicSubscription = "ElectronicsSubscription";
string garmentSubscription = "GarmentsSubscription";



IDurableTopicSubscription? electronicsSharedSubs = CreateDurableSubscription(electronicsTopic, electronicSubscription, SubscriptionPolicy.Shared);
//IDurableTopicSubscription? electronicsSharedSubs1 = CreateDurableSubscription(electronicsTopic, electronicSubscription, SubscriptionPolicy.Shared);
//IDurableTopicSubscription? garmentsExclusiveSubs = CreateDurableSubscription(garmentsTopic, garmentSubscription, SubscriptionPolicy.Exclusive);
//IDurableTopicSubscription? garmentsExclusiveSubs1 = CreateDurableSubscription(garmentsTopic, garmentSubscription, SubscriptionPolicy.Exclusive);

//IDurableTopicSubscription? allOrdersSubscription = CreatePatternSubscription("*Orders", "AllOrdersSubscription");

Console.WriteLine("\nPress any key to stop all subscribers...");
Console.ReadLine();

electronicsSharedSubs?.UnSubscribe();
//garmentsExclusiveSubs?.UnSubscribe();
//allOrdersSubscription?.UnSubscribe();
Console.WriteLine("\nAll topic subscriptions have been unsubscribed successfully.");

cache?.Dispose();


IDurableTopicSubscription? CreateDurableSubscription(string topicName, string subscriptionName, SubscriptionPolicy policy)
{
    try
    {
        ITopic? topic = cache?.MessagingService.GetTopic(topicName);

        if (topic == null)
        {
            topic = cache?.MessagingService.CreateTopic(topicName);
        }

        IDurableTopicSubscription subscription = topic.CreateDurableSubscription(
            subscriptionName,
            policy,
            MessageReceivedCallback,
            TimeSpan.FromHours(1)
        );

        // Print output on console
        Console.WriteLine($"\nDurable subscriber '{subscriptionName}' created on topic '{topicName}' with policy '{policy}'.");

        // Return the created subscription
        return subscription;
    }
    catch (CacheException ex) when (ex.ErrorCode == NCacheErrorCodes.SUBSCRIPTION_EXISTS)
    {
        // Handle case where subscription with same name already exists
        Console.WriteLine($"\nActive subscription '{subscriptionName}' already exists for topic '{topicName}'.");
        return null;
    }
    catch (Exception ex)
    {
        // Handle other errors
        Console.WriteLine($"\nError creating subscriber for topic '{topicName}': {ex.Message}");
        return null;
    }
}

IDurableTopicSubscription? CreatePatternSubscription(string topicPattern, string subscriptionName)
{
    // Retrieve topics matching the specified pattern
    ITopic? topic = cache?.MessagingService.GetTopic(topicPattern, TopicSearchOptions.ByPattern);

    // Check if topic exists or not
    if (topic != null)
    {
        // Create durable subscription with 1-hour expiration
        IDurableTopicSubscription subscription = topic.CreateDurableSubscription(
            subscriptionName,
            SubscriptionPolicy.Shared,
            MessageReceivedCallbackPatternBased,
            TimeSpan.FromHours(1)
        );

        // Print output on console
        Console.WriteLine($"\nPattern-based durable subscriber '{subscriptionName}' created for topics matching '{topicPattern}'.");

        // Return the created subscription
        return subscription;
    }
    else
    {
        // No matching topics found
        Console.WriteLine($"\nNo topics found matching pattern '{topicPattern}'.");

        // Return null if no matching topics found
        return null;
    }
}

void MessageReceivedCallback(object sender, MessageEventArgs args)
{
    // Print message details on console
    Console.WriteLine($"Message received for topic '{args.TopicName}' with message id '{((Alachisoft.NCache.Sample.Data.Order)args.Message.Payload).OrderID}'.");
}

void MessageReceivedCallbackPatternBased(object sender, MessageEventArgs args)
{
    // Print message details on console
    Console.WriteLine($"Message received on pattern-based subscription for topic '{args.TopicName}'.");
}
