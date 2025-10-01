using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CloudTechSolutions.Functions
{
    /// <summary>
    /// AZ-204 EXAM FOCUS: HTTP Trigger Function for Customer API
    /// 
    /// KEY EXAM CONCEPTS:
    /// 1. HTTP Trigger - Creates REST API endpoints using Azure Functions
    /// 2. Authorization Levels - Control access to function endpoints
    /// 3. Request/Response Handling - Process HTTP requests and return responses
    /// 4. API Gateway Pattern - Serverless API implementation
    /// 
    /// EXAM SCENARIOS:
    /// - REST API endpoints for web applications
    /// - Microservices architecture
    /// - Mobile app backends
    /// - Third-party integrations
    /// - Webhook endpoints
    /// 
    /// IMPORTANT FOR EXAM:
    /// - AuthorizationLevel.Function requires function key
    /// - AuthorizationLevel.Anonymous allows public access
    /// - AuthorizationLevel.Admin requires master key
    /// - Use async/await for I/O operations
    /// - Return appropriate HTTP status codes
    /// - Implement proper error handling and validation
    /// </summary>
    public static class CustomerAPI
    {
        [FunctionName("CustomerAPI")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            // EXAM CONCEPT: HTTP trigger parameters
            // - AuthorizationLevel.Function: Requires function key for access
            // - "get", "post": Supported HTTP methods
            // - Route = null: Uses default route (/api/FunctionName)
            // - HttpRequest req: Contains request data and headers
            
            log.LogInformation("C# HTTP trigger function processed a request.");

            try
            {
                // EXAM CONCEPT: HTTP method handling
                switch (req.Method.ToUpper())
                {
                    case "GET":
                        return await HandleGetRequest(req, log);
                    case "POST":
                        return await HandlePostRequest(req, log);
                    case "PUT":
                        return await HandlePutRequest(req, log);
                    case "DELETE":
                        return await HandleDeleteRequest(req, log);
                    default:
                        return new BadRequestObjectResult($"Method {req.Method} not supported");
                }
            }
            catch (Exception ex)
            {
                // EXAM TIP: Always handle exceptions in HTTP functions
                log.LogError(ex, $"Error processing request: {ex.Message}");
                return new StatusCodeResult(500);
            }
        }
        
        // EXAM CONCEPT: GET request handling
        private static async Task<IActionResult> HandleGetRequest(HttpRequest req, ILogger log)
        {
            // EXAM SCENARIO: Query parameter extraction
            string name = req.Query["name"];
            string id = req.Query["id"];
            
            // EXAM CONCEPT: Database operations
            if (!string.IsNullOrEmpty(id))
            {
                // EXAM SCENARIO: Retrieve customer by ID
                // - Query Cosmos DB for customer data
                // - Return customer information
                // - Handle not found scenarios
                
                var customer = await GetCustomerById(id);
                if (customer == null)
                {
                    return new NotFoundObjectResult($"Customer with ID {id} not found");
                }
                
                return new OkObjectResult(customer);
            }
            
            // EXAM SCENARIO: List all customers with optional filtering
            var customers = await GetAllCustomers(name);
            return new OkObjectResult(customers);
        }
        
        // EXAM CONCEPT: POST request handling
        private static async Task<IActionResult> HandlePostRequest(HttpRequest req, ILogger log)
        {
            // EXAM CONCEPT: Request body processing
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            
            if (string.IsNullOrEmpty(requestBody))
            {
                return new BadRequestObjectResult("Request body is required");
            }
            
            // EXAM CONCEPT: JSON deserialization
            dynamic data = JsonConvert.DeserializeObject(requestBody);
            
            // EXAM SCENARIO: Customer creation
            // - Validate required fields
            // - Check for duplicate customers
            // - Save to Cosmos DB
            // - Return created customer with ID
            
            var customer = new
            {
                Id = Guid.NewGuid().ToString(),
                Name = data?.name,
                Email = data?.email,
                CreatedAt = DateTime.UtcNow
            };
            
            await SaveCustomer(customer);
            
            return new CreatedResult($"/api/customer/{customer.Id}", customer);
        }
        
        // EXAM CONCEPT: PUT request handling
        private static async Task<IActionResult> HandlePutRequest(HttpRequest req, ILogger log)
        {
            // EXAM SCENARIO: Customer update
            // - Extract customer ID from route or body
            // - Validate customer exists
            // - Update customer data
            // - Return updated customer
            
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic data = JsonConvert.DeserializeObject(requestBody);
            
            var customer = await UpdateCustomer(data);
            return new OkObjectResult(customer);
        }
        
        // EXAM CONCEPT: DELETE request handling
        private static async Task<IActionResult> HandleDeleteRequest(HttpRequest req, ILogger log)
        {
            // EXAM SCENARIO: Customer deletion
            // - Extract customer ID from query parameters
            // - Validate customer exists
            // - Soft delete or hard delete
            // - Return appropriate status code
            
            string id = req.Query["id"];
            if (string.IsNullOrEmpty(id))
            {
                return new BadRequestObjectResult("Customer ID is required");
            }
            
            await DeleteCustomer(id);
            return new NoContentResult();
        }
        
        // EXAM CONCEPT: Helper methods for data operations
        private static async Task<object> GetCustomerById(string id)
        {
            // EXAM SCENARIO: Database query using connection string
            // - Use connection string from app settings
            // - Implement proper error handling
            // - Return customer object or null
            
            // EXAM TIP: Connection string is automatically bound from app settings
            // The framework reads from local.settings.json (local) or Function App settings (Azure)
            var connectionString = Environment.GetEnvironmentVariable("DatabaseConnection");
            
            // EXAM SCENARIO: Database operations
            // - Open connection using connection string
            // - Execute query
            // - Handle exceptions
            // - Close connection properly
            
            return new { /* customer data */ };
        }
        
        private static async Task<object> GetAllCustomers(string nameFilter)
        {
            // EXAM SCENARIO: Cosmos DB query with filtering
            // - Implement pagination for large datasets
            // - Apply name filter if provided
            // - Return list of customers
            return new object[] { /* customer list */ };
        }
        
        private static async Task SaveCustomer(object customer)
        {
            // EXAM SCENARIO: Cosmos DB insert
            // - Validate customer data
            // - Generate unique ID
            // - Save to database
            // - Handle conflicts
        }
        
        private static async Task<object> UpdateCustomer(dynamic data)
        {
            // EXAM SCENARIO: Cosmos DB update
            // - Find existing customer
            // - Update fields
            // - Save changes
            // - Return updated customer
            return new { /* updated customer */ };
        }
        
        private static async Task DeleteCustomer(string id)
        {
            // EXAM SCENARIO: Cosmos DB delete
            // - Find customer by ID
            // - Delete or mark as deleted
            // - Handle cascade deletes if needed
        }
    }
}
