// See https://aka.ms/new-console-template for more information
using Alachisoft.NCache.Client;
using Alachisoft.NCache.Runtime.Caching;
using Alachisoft.NCache.Runtime.Caching.Messaging;
using Alachisoft.NCache.Runtime.Events;
using Alachisoft.NCache.Runtime.Exceptions;
using Alachisoft.NCache.Sample.Data;

string cacheName = "ctPartitionedReplicaCache";
const int MESSAGES_TO_PUBLISH = 30;

ICache cache = CacheManager.GetCache(cacheName);

//Topic names
string electronicsTopic = "ElectronicsOrders";
string garmentsTopic = "GarmentsOrders";

//ITopic? topic = cache?.MessagingService.GetTopic(electronicsTopic);

//ITopic? topic = cache?.MessagingService.GetTopic(electronicsTopic, TopicSearchOptions.ByName);

DeleteTopic(electronicsTopic);
var topic = cache?.MessagingService.CreateTopic(electronicsTopic);


topic.MessageDeliveryFailure += MessageDeliveryFailure;

//var order = "test";
//Message message = new Message(order);





//Console.ReadLine();

//// Creating tasks for publishers
var electronicsOrder = new Task(() => RunPublisher<ElectronicsOrder>(electronicsTopic));
//var garmentsOrder = new Task(() => RunBulkPublisher<GarmentsOrder>(garmentsTopic));
//var garmentsAsyncOrder = new Task(() => RunAsyncPublisher<GarmentsOrder>(garmentsTopic));

// Starting publisher tasks
Console.WriteLine($"Starting 3 Publishers... Publishers will stop after publishing {MESSAGES_TO_PUBLISH} messages each.");
electronicsOrder.Start();

//electronicsOrder.Start();
//garmentsOrder.Start();
//garmentsAsyncOrder.Start();
Console.WriteLine("\nPublishers started successfully.");

// Waits for user input before cleaning up
Console.WriteLine("\nPress any key to delete topics...");
Console.ReadKey();

// Deleting topics created for this sample
DeleteTopic(electronicsTopic);
DeleteTopic(garmentsTopic);

Console.WriteLine("\nTopics deleted successfully.");

// Dispose cache instance once done
cache?.Dispose();


/// ------------------------------------------------------------------------------
/// <summary>
/// Method to start publishing messages synchronously to a specific topic
/// Each message is published individually with confirmation
/// </summary>
/// <typeparam name="T">Type of order being published</typeparam>
/// <param name="topicName">Name of the topic to publish to</param>
void RunPublisher<T>(string topicName) where T : Order, new()
{
    // Creating or getting the topic if it already exists
    ITopic topic = GetOrCreateTopic(topicName);

    // Register message delivery failure event handler
    topic.MessageDeliveryFailure += MessageDeliveryFailure;

    // Publish set amount of messages on the topic
    for (int i = 0; i < MESSAGES_TO_PUBLISH; i++)
    {
        // Generate sample order and wrap it in a message
        T order = Order.GenerateOrder<T>();
        Message message = new Message(order, TimeSpan.FromSeconds(15));

        try
        {
            // Publish message synchronously
            topic.Publish(message,   DeliveryOption.All, notifyDeliveryFailure: true);
        }
        catch
        {
            // Handle topic deletion or unavailability
            Console.WriteLine($"{topicName} no longer publishable (topic may have been deleted).");

            // Exit the publishing loop
            break;
        }

        // Output published message on console
        Console.WriteLine($"Message for {typeof(T).Name} OrderId: {order.OrderID} generated");

        // Wait for 5 seconds before publishing the next message
        Task.Delay(TimeSpan.FromSeconds(2)).Wait();
    }
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to publishe multiple messages at once using the Bulk API
/// This is more efficient when sending messages one by one
/// </summary>
/// <typeparam name="T">Type of order being published</typeparam>
/// <param name="topicName">Name of the topic to publish to</param>
void RunBulkPublisher<T>(string topicName) where T : Order, new()
{
    // Creating or getting the topic if it already exists
    ITopic topic = GetOrCreateTopic(topicName);

    // Register message delivery failure event handler
    topic.MessageDeliveryFailure += MessageDeliveryFailure;

    // Publish set amount of bulk messages on the topic
    for (int i = 0; i < MESSAGES_TO_PUBLISH; i++)
    {
        // Generate sample order
        T order = Order.GenerateOrder<T>();

        // Generate multiple messages for bulk publishing
        var messageList = GenerateMessages(order);

        try
        {
            // Publish multiple messages in one call
            IDictionary<Message, Exception> messageExceptions = topic.PublishBulk(messageList, notifyDeliveryFailure: true);

            // Check if any exceptions occurred during publishing
            if (messageExceptions.Count > 0)
            {
                // Throw an exception with the count of failed messages
                throw new Exception($"{nameof(topic.PublishBulk)} encountered {messageExceptions.Count} exceptions.");
            }
        }
        catch
        {
            // Handle topic deletion or unavailability
            Console.WriteLine($"{topicName} no longer publishable (topic may have been deleted).");

            // Exit the publishing loop
            break;
        }

        // Output published message count on console
        Console.WriteLine($"{messageList.Count} messages for {typeof(T).Name} generated");

        // Wait for 5 seconds before publishing the next message
        Task.Delay(TimeSpan.FromSeconds(5)).Wait();
    }
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to publish messages asynchronously without blocking the calling thread
/// </summary>
/// <typeparam name="T">Type of order being published</typeparam>
/// <param name="topicName">Name of the topic to publish to</param>
void RunAsyncPublisher<T>(string topicName) where T : Order, new()
{
    // Creating or getting the topic if it already exists
    ITopic topic = GetOrCreateTopic(topicName);

    // Register message delivery failure event handler
    topic.MessageDeliveryFailure += MessageDeliveryFailure;

    // Asynchronously publish set amount of messages on the topic
    for (int i = 0; i < MESSAGES_TO_PUBLISH; i++)
    {
        // Generate sample order and wrap it in a message
        T order = Order.GenerateOrder<T>();
        Message message = new Message(order, TimeSpan.FromSeconds(15));

        try
        {
            // Publish the message asynchronously
            topic.Publish(message, DeliveryOption.All, notifyDeliveryFailure: true);
        }
        catch
        {
            // Handle topic deletion or unavailability
            Console.WriteLine($"{topicName} no longer publishable (topic may have been deleted).");

            // Exit the publishing loop
            break;
        }

        // Output published message on console
        Console.WriteLine($"Message for {typeof(T).Name} OrderId: {order.OrderID} generated");

        // Wait for 5 seconds before publishing the next message
        Task.Delay(TimeSpan.FromSeconds(5)).Wait();
    }
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to retrieve an existing topic if available, or create a new one if not
/// </summary>
/// <param name="topicName">Name of the topic</param>
/// <returns>Instance of ITopic</returns>
ITopic? GetOrCreateTopic(string topicName)
{
    try
    {
        // Retrieve the topic from cache
        ITopic? topic = cache?.MessagingService.GetTopic(topicName);

        // Check if topic does not exist
        if (topic == null)
        {
            // Create a new topic
            topic = cache?.MessagingService.CreateTopic(topicName);
        }

        // return the topic instance
        return topic;
    }
    catch (Exception ex)
    {
        // output error on console
        Console.WriteLine($"\nError creating subscriber for topic '{topicName}': {ex.Message}");

        // return null in case of error
        return null;
    }
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to delete a topic from the cache
/// </summary>
/// <param name="topicName">Name of the topic to delete</param>
void DeleteTopic(string topicName)
{
    // Validate topic name
    if (string.IsNullOrEmpty(topicName))
    {
        Console.WriteLine("Topic name cannot be null or empty.");
    }
    else
    {
        cache?.MessagingService.DeleteTopic(topicName);
    }
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to handle the MessageDeliveryFailure event triggered when a message cannot be delivered
/// </summary>
/// <param name="sender">Source of the event</param>
/// <param name="args">Event arguments containing failure reason and message details</param>
void MessageDeliveryFailure(object sender, MessageFailedEventArgs args)
{
    Console.WriteLine($"Message not delivered. Reason: {args.MessageFailureReason}");
}

/// ------------------------------------------------------------------------------
/// <summary>
/// Method to generate a small batch of messages for bulk publishing
/// </summary>
/// <typeparam name="T">Type of order object contained in the messages</typeparam>
/// <param name="order">Order object to wrap in each message</param>
/// <returns>List of message and delivery option tuples for bulk publishing</returns>
List<Tuple<Message, DeliveryOption>> GenerateMessages<T>(T order)
{
    List<Tuple<Message, DeliveryOption>> messages = new();

    for (int i = 0; i < 5; i++)
    {
        Message message = new Message(order, TimeSpan.FromSeconds(15));
        messages.Add(new Tuple<Message, DeliveryOption>(message, DeliveryOption.Any));
    }

    return messages;
}
