using System;
using System.Threading.Tasks;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.WebJobs.Extensions.CosmosDB;
using Microsoft.Azure.WebJobs.Extensions.ServiceBus;
using Microsoft.Azure.WebJobs.Extensions.Storage;

namespace CloudTechSolutions.Functions
{
    /// <summary>
    /// AZ-204 EXAM FOCUS: Connection String Configuration Best Practices
    /// 
    /// KEY EXAM CONCEPTS:
    /// 1. Connection String Attributes - Bind connection strings to function parameters
    /// 2. Environment Configuration - Use local.settings.json for local development
    /// 3. Azure Configuration - Use Function App settings for production
    /// 4. Security - Never hardcode connection strings in code
    /// 
    /// EXAM SCENARIOS:
    /// - Database connections (SQL Database, Cosmos DB)
    /// - Service Bus connections
    /// - Storage account connections
    /// - External service connections
    /// 
    /// IMPORTANT FOR EXAM:
    /// - Use Connection attribute to reference app settings
    /// - local.settings.json for local development
    /// - Function App Configuration for Azure deployment
    /// - Never put connection strings in host.json
    /// - Use Environment.GetEnvironmentVariable() for custom scenarios
    /// </summary>
    public static class ConnectionStringExample
    {
        /// <summary>
        /// EXAM CONCEPT: Service Bus Connection String Configuration
        /// 
        /// CORRECT APPROACH:
        /// - Use Connection attribute with setting name
        /// - Setting name maps to local.settings.json (local) or Function App settings (Azure)
        /// - Framework automatically resolves the connection string
        /// </summary>
        [FunctionName("ServiceBusExample")]
        public static void ServiceBusExample(
            [ServiceBusTrigger("example-queue", Connection = "ServiceBusConnection")] string message,
            ILogger log)
        {
            // EXAM TIP: Connection string is automatically bound
            // Framework reads "ServiceBusConnection" from:
            // - local.settings.json Values section (local development)
            // - Function App Configuration (Azure deployment)
            
            log.LogInformation($"Processing message: {message}");
        }

        /// <summary>
        /// EXAM CONCEPT: Cosmos DB Connection String Configuration
        /// 
        /// CORRECT APPROACH:
        /// - Use Connection attribute with setting name
        /// - Setting name maps to app configuration
        /// - Framework handles connection string resolution
        /// </summary>
        [FunctionName("CosmosDBExample")]
        public static void CosmosDBExample(
            [CosmosDBTrigger(
                databaseName: "exampledb",
                containerName: "examplecontainer",
                Connection = "CosmosDBConnection",
                LeaseContainerName = "leases",
                CreateLeaseContainerIfNotExists = true
            )] IReadOnlyList<dynamic> documents,
            ILogger log)
        {
            // EXAM TIP: Connection string is automatically bound
            // Framework reads "CosmosDBConnection" from app settings
            
            if (documents != null && documents.Count > 0)
            {
                log.LogInformation($"Processing {documents.Count} documents");
            }
        }

        /// <summary>
        /// EXAM CONCEPT: Blob Storage Connection String Configuration
        /// 
        /// CORRECT APPROACH:
        /// - Use Connection attribute with setting name
        /// - Default connection string name is "AzureWebJobsStorage"
        /// - Can specify custom connection string name
        /// </summary>
        [FunctionName("BlobStorageExample")]
        public static void BlobStorageExample(
            [BlobTrigger("example-container/{name}", Connection = "AzureWebJobsStorage")] Stream blob,
            string name,
            ILogger log)
        {
            // EXAM TIP: Connection string is automatically bound
            // Framework reads "AzureWebJobsStorage" from app settings
            
            log.LogInformation($"Processing blob: {name}");
        }

        /// <summary>
        /// EXAM CONCEPT: Custom Connection String Usage
        /// 
        /// CORRECT APPROACH:
        /// - Use Environment.GetEnvironmentVariable() for custom scenarios
        /// - Framework automatically reads from app settings
        /// - Works in both local and Azure environments
        /// </summary>
        [FunctionName("CustomConnectionExample")]
        public static async Task CustomConnectionExample(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req,
            ILogger log)
        {
            // EXAM TIP: Get connection string from environment variables
            // Framework automatically maps app settings to environment variables
            
            var databaseConnection = Environment.GetEnvironmentVariable("DatabaseConnection");
            var customServiceConnection = Environment.GetEnvironmentVariable("CustomServiceConnection");
            
            if (string.IsNullOrEmpty(databaseConnection))
            {
                log.LogError("DatabaseConnection not found in app settings");
                return;
            }
            
            // EXAM SCENARIO: Use connection string for database operations
            // - Open connection
            // - Execute queries
            // - Handle exceptions
            // - Close connection
            
            log.LogInformation("Database connection string retrieved successfully");
        }

        /// <summary>
        /// EXAM CONCEPT: Multiple Connection Strings
        /// 
        /// CORRECT APPROACH:
        /// - Each service can have its own connection string
        /// - Use descriptive names for connection string settings
        /// - Framework resolves each connection string independently
        /// </summary>
        [FunctionName("MultipleConnectionsExample")]
        public static void MultipleConnectionsExample(
            [ServiceBusTrigger("orders", Connection = "ServiceBusConnection")] string orderMessage,
            [CosmosDB(
                databaseName: "ordersdb",
                containerName: "orders",
                Connection = "CosmosDBConnection"
            )] IAsyncCollector<dynamic> ordersCollector,
            [Blob("reports/{DateTime:yyyy/MM/dd}/order-report.json", FileAccess.Write, Connection = "ReportsStorage")] Stream reportBlob,
            ILogger log)
        {
            // EXAM TIP: Multiple connection strings can be used in the same function
            // Each connection string is resolved independently from app settings
            
            log.LogInformation("Processing order with multiple connection strings");
            
            // EXAM SCENARIO: Use different connection strings for different services
            // - ServiceBusConnection for message processing
            // - CosmosDBConnection for document storage
            // - ReportsStorage for file storage
        }
    }

    /// <summary>
    /// EXAM CONCEPT: Connection String Configuration Summary
    /// 
    /// CORRECT PRACTICES:
    /// 1. Use Connection attribute with setting name
    /// 2. Configure in local.settings.json for local development
    /// 3. Configure in Function App settings for Azure deployment
    /// 4. Use Environment.GetEnvironmentVariable() for custom scenarios
    /// 5. Never hardcode connection strings in code
    /// 6. Never put connection strings in host.json
    /// 
    /// INCORRECT PRACTICES:
    /// 1. Hardcoding connection strings in function code
    /// 2. Putting connection strings in host.json
    /// 3. Using global variables for connection strings
    /// 4. Not using the Connection attribute
    /// </summary>
    public static class ConnectionStringBestPractices
    {
        // EXAM TIP: This class demonstrates the correct and incorrect approaches
        // for connection string configuration in Azure Functions
        
        /// <summary>
        /// CORRECT: Using Connection attribute
        /// </summary>
        [FunctionName("CorrectConnectionUsage")]
        public static void CorrectUsage(
            [ServiceBusTrigger("queue", Connection = "ServiceBusConnection")] string message,
            ILogger log)
        {
            // Connection string automatically resolved from app settings
        }
        
        /// <summary>
        /// CORRECT: Using Environment.GetEnvironmentVariable for custom scenarios
        /// </summary>
        [FunctionName("CorrectCustomConnectionUsage")]
        public static void CorrectCustomUsage(ILogger log)
        {
            var connectionString = Environment.GetEnvironmentVariable("CustomConnection");
            // Use connection string for custom operations
        }
        
        /// <summary>
        /// INCORRECT: Hardcoding connection string (DON'T DO THIS)
        /// </summary>
        [FunctionName("IncorrectHardcodedConnection")]
        public static void IncorrectHardcoded(ILogger log)
        {
            // DON'T DO THIS - Hardcoded connection string
            // var connectionString = "Endpoint=sb://hardcoded.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=hardcoded-key";
        }
        
        /// <summary>
        /// INCORRECT: Using global variables (DON'T DO THIS)
        /// </summary>
        public static class IncorrectGlobalVariables
        {
            // DON'T DO THIS - Global connection string variable
            // private static readonly string GlobalConnectionString = Environment.GetEnvironmentVariable("ConnectionString");
        }
    }
}
