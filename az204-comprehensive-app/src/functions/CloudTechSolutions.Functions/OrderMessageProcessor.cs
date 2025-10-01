using System;
using System.Collections.Generic;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CloudTechSolutions.Functions
{
    /// <summary>
    /// AZ-204 EXAM FOCUS: Service Bus Queue Trigger Function
    /// 
    /// KEY EXAM CONCEPTS:
    /// 1. Service Bus Queue Trigger - Processes messages from Azure Service Bus queues
    /// 2. Message Processing - Handles asynchronous message processing
    /// 3. Decoupling - Separates message producers from consumers
    /// 4. Reliability - Built-in retry and dead letter queue support
    /// 
    /// EXAM SCENARIOS:
    /// - Order processing workflows
    /// - Background job processing
    /// - Event-driven architecture
    /// - Microservices communication
    /// - Batch processing
    /// - Integration with external systems
    /// 
    /// IMPORTANT FOR EXAM:
    /// - Service Bus queues provide FIFO message ordering
    /// - Messages are processed in batches for efficiency
    /// - Dead letter queues handle failed messages
    /// - Use connection string from app settings
    /// - Implement idempotent message processing
    /// - Handle poison messages (messages that repeatedly fail)
    /// </summary>
    public class OrderMessageProcessor
    {
        [FunctionName("OrderMessageProcessor")]
        public void Run([ServiceBusTrigger("myqueue", Connection = "ServiceBusConnection")]string myQueueItem, ILogger log)
        {
            // EXAM CONCEPT: Service Bus queue trigger parameters
            // - "myqueue": Name of the Service Bus queue
            // - Connection: Service Bus connection string setting name
            // - string myQueueItem: The message content as string
            //
            // EXAM TIP: Connection String Best Practices
            // 1. Use Connection attribute with setting name (e.g., "ServiceBusConnection")
            // 2. Framework automatically reads from local.settings.json (local) or Function App settings (Azure)
            // 3. Never hardcode connection strings in code
            // 4. Never put connection strings in host.json
            // 5. Use descriptive names for connection string settings
            
            log.LogInformation($"C# ServiceBus queue trigger function processed message: {myQueueItem}");
            
            try
            {
                // EXAM CONCEPT: Message deserialization
                var orderMessage = JsonConvert.DeserializeObject<OrderMessage>(myQueueItem);
                
                // EXAM SCENARIO: Order processing workflow
                ProcessOrder(orderMessage, log);
                
                log.LogInformation($"Order {orderMessage.OrderId} processed successfully");
                
            }
            catch (JsonException ex)
            {
                // EXAM TIP: Handle malformed messages
                log.LogError(ex, $"Invalid message format: {myQueueItem}");
                
                // EXAM SCENARIO: Send to dead letter queue
                // Service Bus automatically handles this for failed messages
                throw; // Re-throw to trigger dead letter queue
            }
            catch (Exception ex)
            {
                // EXAM TIP: Handle processing errors
                log.LogError(ex, $"Error processing order message: {ex.Message}");
                
                // EXAM SCENARIO: Implement retry logic
                // - Log error details
                // - Send notification to operations team
                // - Consider exponential backoff
                
                throw; // Re-throw to trigger retry mechanism
            }
        }
        
        // EXAM CONCEPT: Order processing logic
        private void ProcessOrder(OrderMessage order, ILogger log)
        {
            // EXAM SCENARIO: Order validation
            ValidateOrder(order);
            
            // EXAM SCENARIO: Inventory check
            CheckInventory(order);
            
            // EXAM SCENARIO: Payment processing
            ProcessPayment(order);
            
            // EXAM SCENARIO: Order fulfillment
            FulfillOrder(order);
            
            // EXAM SCENARIO: Send notifications
            SendOrderConfirmation(order);
        }
        
        // EXAM CONCEPT: Helper methods for order processing
        private void ValidateOrder(OrderMessage order)
        {
            // EXAM SCENARIO: Order validation
            // - Check required fields
            // - Validate customer information
            // - Verify order items
            // - Check business rules
        }
        
        private void CheckInventory(OrderMessage order)
        {
            // EXAM SCENARIO: Inventory management
            // - Query inventory database
            // - Reserve items
            // - Handle out-of-stock scenarios
            // - Update inventory levels
        }
        
        private void ProcessPayment(OrderMessage order)
        {
            // EXAM SCENARIO: Payment processing
            // - Validate payment information
            // - Process credit card payment
            // - Handle payment failures
            // - Update payment status
        }
        
        private void FulfillOrder(OrderMessage order)
        {
            // EXAM SCENARIO: Order fulfillment
            // - Generate shipping labels
            // - Update order status
            // - Send to warehouse
            // - Track shipment
        }
        
        private void SendOrderConfirmation(OrderMessage order)
        {
            // EXAM SCENARIO: Customer notifications
            // - Send email confirmation
            // - Send SMS notification
            // - Update customer portal
            // - Send to notification service
        }
    }
    
    /// <summary>
    /// EXAM CONCEPT: Message data model
    /// 
    /// KEY POINTS:
    /// - Use strongly-typed models for message processing
    /// - Include all necessary order information
    /// - Add validation attributes if needed
    /// - Consider versioning for message schema changes
    /// </summary>
    public class OrderMessage
    {
        public string OrderId { get; set; }
        public string CustomerId { get; set; }
        public List<OrderItem> Items { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime OrderDate { get; set; }
    }
    
    public class OrderItem
    {
        public string ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
