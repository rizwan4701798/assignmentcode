using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Runtime.Caching.Messaging;

string cacheName = "ctPartitionedReplicaCache";

var cache = CacheManager.GetCache(cacheName);
Console.WriteLine("Cache connected successfully.");

//Topic names
string electronicsTopic = "ElectronicsOrders";

ITopicSubscription electronicsSubscription = CreateSubscription(electronicsTopic);




Console.WriteLine("\nPress any key to unsubscribe from all topics...");
Console.ReadLine();

electronicsSubscription?.UnSubscribe();

Console.WriteLine("\nAll topic subscriptions have been unsubscribed successfully.");

cache?.Dispose();


ITopicSubscription? CreateSubscription(string topicName)
{
    try
    {
        ITopic? topic = cache?.MessagingService.GetTopic(topicName);

        if (topic == null)
        {
            topic = cache?.MessagingService.CreateTopic(topicName);
        }

        // Create a durable subscription
        ITopicSubscription subscription = topic.CreateSubscription(MessageReceivedCallback);

        // Print output on console
        Console.WriteLine($"\nNon-durable subscriber created for topic '{topicName}'.");

        // Return the created subscription
        return subscription;
    }
    catch (Exception ex)
    {
        // Handle other errors
        Console.WriteLine($"\nError creating subscriber for topic '{topicName}': {ex.Message}");

        // return null in case of error
        return null;
    }
}


ITopicSubscription? CreatePatternSubscription(string pattern)
{
    // Retrieve topics matching the specified pattern
    ITopic? patternTopic = cache.MessagingService.GetTopic(pattern, TopicSearchOptions.ByPattern);

    // Check if matching topics exist or not
    if (patternTopic != null)
    {
        // Create a pattern-based subscription
        ITopicSubscription subscription = patternTopic.CreateSubscription(PatternMessageReceivedCallback);

        // Print output on console
        Console.WriteLine($"\nPattern-based subscriber created for topics matching '{pattern}'.");

        // Return the created subscription
        return subscription;
    }
    else
    {
        // Print output on console if no matching topics found
        Console.WriteLine($"\nNo topics found matching pattern '{pattern}'.");

        return null;
    }
}

void MessageReceivedCallback(object sender, MessageEventArgs args)
{
    Console.WriteLine($"Message received for topic '{args.TopicName}'.");
}

void PatternMessageReceivedCallback(object sender, MessageEventArgs args)
{
    Console.WriteLine($"Message received on pattern-based subscription for topic '{args.TopicName}'.");
}
