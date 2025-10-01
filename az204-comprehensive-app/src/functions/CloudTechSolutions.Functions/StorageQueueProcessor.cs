using System;
using System.Threading.Tasks;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CloudTechSolutions.Functions
{
    /// <summary>
    /// AZ-204 EXAM FOCUS: Azure Storage Queue Processing
    /// 
    /// KEY EXAM CONCEPTS:
    /// 1. Azure Storage Queue Client - Direct queue operations
    /// 2. Message Visibility - Ensuring exclusive message processing
    /// 3. Message Lifecycle - Retrieve, process, delete pattern
    /// 4. Error Handling - Poison message management
    /// 5. Connection Management - Storage account connection strings
    /// 
    /// EXAM SCENARIOS:
    /// - Order processing with exclusive access
    /// - Background job processing
    /// - File processing workflows
    /// - Notification processing
    /// - Data synchronization tasks
    /// 
    /// IMPORTANT FOR EXAM:
    /// - Use ReceiveMessageAsync() for exclusive message access
    /// - Always delete messages after successful processing
    /// - Handle visibility timeout for long-running operations
    /// - Implement retry logic for transient failures
    /// - Use proper connection string management
    /// </summary>
    public class StorageQueueProcessor
    {
        private readonly QueueClient _queueClient;
        private readonly ILogger<StorageQueueProcessor> _logger;

        public StorageQueueProcessor(ILogger<StorageQueueProcessor> logger)
        {
            _logger = logger;
            
            // EXAM CONCEPT: Azure Storage Queue Client Initialization
            // This demonstrates the exact pattern from the exam question
            string connectionString = Environment.GetEnvironmentVariable("StorageAccountConnectionString");
            _queueClient = new QueueClient(connectionString, "orders");
        }

        /// <summary>
        /// EXAM CONCEPT: Manual Queue Processing
        /// This method demonstrates the exact code pattern from the exam question
        /// </summary>
        [FunctionName("ProcessStorageQueueMessage")]
        public async Task ProcessStorageQueueMessage()
        {
            try
            {
                // EXAM CONCEPT: Ensure queue exists
                await _queueClient.CreateIfNotExistsAsync();
                
                // EXAM CONCEPT: Initialize message variable (as shown in exam question)
                QueueMessage message = null;
                
                // EXAM CONCEPT: Retrieve message with exclusive access
                // This is the CORRECT answer to the exam question
                // ReceiveMessageAsync() makes the message invisible to other clients
                // for the visibility timeout period (default 30 seconds)
                message = await _queueClient.ReceiveMessageAsync();
                
                if (message != null)
                {
                    _logger.LogInformation($"Processing message: {message.MessageId}");
                    
                    try
                    {
                        // EXAM CONCEPT: Process the message
                        await ProcessOrderMessage(message.Body.ToString());
                        
                        // EXAM CONCEPT: Delete message after successful processing
                        // This removes the message from the queue permanently
                        await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
                        
                        _logger.LogInformation($"Message {message.MessageId} processed and deleted successfully");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error processing message {message.MessageId}: {ex.Message}");
                        
                        // EXAM CONCEPT: Message will become visible again after visibility timeout
                        // No explicit action needed - message will be retried automatically
                        throw;
                    }
                }
                else
                {
                    _logger.LogInformation("No messages available in queue");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in queue processing: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// EXAM CONCEPT: Alternative approach using Queue Trigger
        /// This shows how to use Azure Functions queue trigger for automatic processing
        /// </summary>
        [FunctionName("StorageQueueTrigger")]
        public async Task StorageQueueTrigger(
            [QueueTrigger("orders", Connection = "StorageAccountConnectionString")] string queueMessage,
            ILogger log)
        {
            // EXAM CONCEPT: Queue trigger automatically handles:
            // - Message retrieval
            // - Visibility management
            // - Message deletion on success
            // - Dead letter queue on failure
            
            log.LogInformation($"Processing queue message: {queueMessage}");
            
            try
            {
                await ProcessOrderMessage(queueMessage);
                log.LogInformation("Message processed successfully");
            }
            catch (Exception ex)
            {
                log.LogError(ex, $"Error processing message: {ex.Message}");
                throw; // This will send message to poison queue after max retries
            }
        }

        /// <summary>
        /// EXAM CONCEPT: Advanced Queue Processing with Visibility Timeout
        /// This demonstrates handling long-running operations
        /// </summary>
        [FunctionName("ProcessLongRunningOrder")]
        public async Task ProcessLongRunningOrder()
        {
            try
            {
                await _queueClient.CreateIfNotExistsAsync();
                
                // EXAM CONCEPT: Extended visibility timeout for long-running operations
                // This makes the message invisible for 5 minutes instead of default 30 seconds
                var options = new ReceiveMessageOptions
                {
                    VisibilityTimeout = TimeSpan.FromMinutes(5)
                };
                
                QueueMessage message = await _queueClient.ReceiveMessageAsync(options);
                
                if (message != null)
                {
                    _logger.LogInformation($"Processing long-running order: {message.MessageId}");
                    
                    try
                    {
                        // EXAM CONCEPT: Long-running operation simulation
                        await ProcessComplexOrder(message.Body.ToString());
                        
                        // EXAM CONCEPT: Delete message after successful completion
                        await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
                        
                        _logger.LogInformation($"Long-running order {message.MessageId} completed successfully");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error processing long-running order {message.MessageId}: {ex.Message}");
                        
                        // EXAM CONCEPT: For long-running operations, consider extending visibility
                        // if processing might take longer than the timeout
                        await ExtendMessageVisibility(message, TimeSpan.FromMinutes(10));
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in long-running order processing: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// EXAM CONCEPT: Message Visibility Extension
        /// Used for long-running operations that might exceed the visibility timeout
        /// </summary>
        private async Task ExtendMessageVisibility(QueueMessage message, TimeSpan newVisibilityTimeout)
        {
            try
            {
                await _queueClient.UpdateMessageAsync(
                    message.MessageId,
                    message.PopReceipt,
                    message.Body,
                    newVisibilityTimeout);
                
                _logger.LogInformation($"Extended visibility for message {message.MessageId} to {newVisibilityTimeout}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to extend visibility for message {message.MessageId}: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// EXAM CONCEPT: Order Message Processing Logic
        /// This integrates with the existing OrderMessage model from OrderMessageProcessor
        /// </summary>
        private async Task ProcessOrderMessage(string messageBody)
        {
            try
            {
                // EXAM CONCEPT: Deserialize message using existing model
                var orderMessage = JsonConvert.DeserializeObject<OrderMessage>(messageBody);
                
                // EXAM CONCEPT: Validate order
                ValidateOrder(orderMessage);
                
                // EXAM CONCEPT: Process order steps
                await CheckInventoryAsync(orderMessage);
                await ProcessPaymentAsync(orderMessage);
                await FulfillOrderAsync(orderMessage);
                await SendOrderConfirmationAsync(orderMessage);
                
                _logger.LogInformation($"Order {orderMessage.OrderId} processed successfully");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, $"Invalid message format: {messageBody}");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing order message: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// EXAM CONCEPT: Complex Order Processing
        /// Simulates long-running operations that require extended visibility timeout
        /// </summary>
        private async Task ProcessComplexOrder(string messageBody)
        {
            var orderMessage = JsonConvert.DeserializeObject<OrderMessage>(messageBody);
            
            _logger.LogInformation($"Starting complex processing for order {orderMessage.OrderId}");
            
            // EXAM CONCEPT: Simulate long-running operations
            await Task.Delay(TimeSpan.FromMinutes(2)); // Simulate processing time
            
            // EXAM CONCEPT: Complex business logic
            await ValidateComplexOrder(orderMessage);
            await ProcessComplexPayment(orderMessage);
            await CoordinateFulfillment(orderMessage);
            
            _logger.LogInformation($"Complex order {orderMessage.OrderId} processing completed");
        }

        // EXAM CONCEPT: Helper methods for order processing
        private void ValidateOrder(OrderMessage order)
        {
            if (string.IsNullOrEmpty(order.OrderId))
                throw new ArgumentException("Order ID is required");
            
            if (order.Items == null || order.Items.Count == 0)
                throw new ArgumentException("Order must contain at least one item");
            
            if (order.TotalAmount <= 0)
                throw new ArgumentException("Order total must be greater than zero");
        }

        private async Task CheckInventoryAsync(OrderMessage order)
        {
            // EXAM CONCEPT: Simulate inventory check
            await Task.Delay(100);
            _logger.LogInformation($"Inventory checked for order {order.OrderId}");
        }

        private async Task ProcessPaymentAsync(OrderMessage order)
        {
            // EXAM CONCEPT: Simulate payment processing
            await Task.Delay(200);
            _logger.LogInformation($"Payment processed for order {order.OrderId}");
        }

        private async Task FulfillOrderAsync(OrderMessage order)
        {
            // EXAM CONCEPT: Simulate order fulfillment
            await Task.Delay(300);
            _logger.LogInformation($"Order {order.OrderId} fulfilled");
        }

        private async Task SendOrderConfirmationAsync(OrderMessage order)
        {
            // EXAM CONCEPT: Simulate notification sending
            await Task.Delay(100);
            _logger.LogInformation($"Confirmation sent for order {order.OrderId}");
        }

        private async Task ValidateComplexOrder(OrderMessage order)
        {
            // EXAM CONCEPT: Complex validation logic
            await Task.Delay(TimeSpan.FromSeconds(30));
            _logger.LogInformation($"Complex validation completed for order {order.OrderId}");
        }

        private async Task ProcessComplexPayment(OrderMessage order)
        {
            // EXAM CONCEPT: Complex payment processing
            await Task.Delay(TimeSpan.FromSeconds(45));
            _logger.LogInformation($"Complex payment processed for order {order.OrderId}");
        }

        private async Task CoordinateFulfillment(OrderMessage order)
        {
            // EXAM CONCEPT: Complex fulfillment coordination
            await Task.Delay(TimeSpan.FromSeconds(30));
            _logger.LogInformation($"Complex fulfillment coordinated for order {order.OrderId}");
        }
    }
}
