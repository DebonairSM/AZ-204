using System;
using System.Collections.Generic;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;

namespace CloudTechSolutions.Functions
{
    /// <summary>
    /// AZ-204 EXAM FOCUS: Cosmos DB Change Feed Trigger Function
    /// 
    /// KEY EXAM CONCEPTS:
    /// 1. Change Feed Trigger - Automatically processes document changes in Cosmos DB
    /// 2. Lease Container - Required for tracking processed changes (prevents duplicate processing)
    /// 3. Batch Processing - Processes multiple document changes in a single execution
    /// 4. Event-Driven Architecture - Responds to data changes in real-time
    /// 
    /// EXAM SCENARIOS:
    /// - Data replication between Cosmos DB containers
    /// - Real-time analytics on document changes
    /// - Audit logging for compliance requirements
    /// - Data synchronization with external systems
    /// 
    /// IMPORTANT FOR EXAM:
    /// - Change Feed only captures INSERT and UPDATE operations (not DELETE)
    /// - Lease container manages checkpointing and prevents duplicate processing
    /// - Functions scale automatically based on partition count
    /// - Use IReadOnlyList for batch processing efficiency
    /// </summary>
    public static class ChangeFeedProcessor
    {
        [FunctionName("ChangeFeedProcessor")]
        public static void Run([CosmosDBTrigger(
            databaseName: "databaseName",           // Target Cosmos DB database
            containerName: "containerName",         // Target container to monitor
            Connection = "CosmosDBConnection",       // Connection string setting name (from app settings)
            LeaseContainerName = "leases",           // Lease container for checkpointing
            CreateLeaseContainerIfNotExists = true  // Auto-create lease container if missing
            )]IReadOnlyList<ToDoItem> input,         // Batch of changed documents
            ILogger log)
        {
            // EXAM TIP: Connection String Configuration
            // The Connection = "CosmosDBConnection" parameter tells the framework to:
            // 1. Look for "CosmosDBConnection" in local.settings.json (local development)
            // 2. Look for "CosmosDBConnection" in Function App settings (Azure deployment)
            // 3. Automatically bind the connection string to the Cosmos DB trigger
            //
            // EXAM BEST PRACTICES:
            // - Use descriptive connection string names
            // - Never hardcode connection strings in code
            // - Never put connection strings in host.json
            // - Use Environment.GetEnvironmentVariable() for custom scenarios
            
            // EXAM TIP: Always check for null/empty input to handle edge cases
            if (input != null && input.Count > 0)
            {
                // EXAM CONCEPT: Batch processing - handle multiple changes efficiently
                log.LogInformation("Documents modified " + input.Count);
                log.LogInformation("First document Id " + input[0].id);
                
                // EXAM SCENARIO: Process each changed document
                foreach (var item in input)
                {
                    // Real-world scenarios:
                    // - Send notifications for document changes
                    // - Update search indexes
                    // - Replicate data to other systems
                    // - Generate analytics reports
                }
            }
        }
    }

    /// <summary>
    /// EXAM CONCEPT: Data Model for Cosmos DB
    /// 
    /// KEY POINTS:
    /// - Must have 'id' property (required by Cosmos DB)
    /// - Use camelCase for JSON serialization
    /// - Include partition key property for optimal performance
    /// </summary>
    public class ToDoItem
    {
        public string id { get; set; }              // Required: Cosmos DB document ID
        public string Description { get; set; }     // Custom property
        // EXAM TIP: Add partition key property for better performance
        // public string Category { get; set; }      // Example partition key
    }
}
