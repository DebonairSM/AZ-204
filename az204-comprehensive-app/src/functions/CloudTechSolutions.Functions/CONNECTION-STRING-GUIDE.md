# Azure Functions Connection String Configuration Guide

## Overview

This guide demonstrates the correct way to configure connection strings in Azure Functions, based on AZ-204 exam best practices.

## Key Concepts

### 1. Connection String Attributes

Use the `Connection` attribute in function parameters to reference connection string settings:

```csharp
[ServiceBusTrigger("queue", Connection = "ServiceBusConnection")] string message
[CosmosDBTrigger(databaseName: "db", containerName: "container", Connection = "CosmosDBConnection")] IReadOnlyList<dynamic> documents
```

### 2. Configuration Sources

The framework automatically resolves connection strings from:

- **Local Development**: `local.settings.json` Values section
- **Azure Deployment**: Function App Configuration settings

### 3. Setting Names

Use descriptive names for connection string settings:

```json
{
  "Values": {
    "ServiceBusConnection": "Endpoint=sb://...",
    "CosmosDBConnection": "AccountEndpoint=https://...",
    "DatabaseConnection": "Server=tcp://..."
  }
}
```

## Correct Approaches

### ✅ Use Connection Attribute

```csharp
[FunctionName("CorrectExample")]
public static void Run(
    [ServiceBusTrigger("queue", Connection = "ServiceBusConnection")] string message,
    ILogger log)
{
    // Connection string automatically resolved from app settings
}
```

### ✅ Use Environment.GetEnvironmentVariable for Custom Scenarios

```csharp
[FunctionName("CustomExample")]
public static void Run(ILogger log)
{
    var connectionString = Environment.GetEnvironmentVariable("CustomConnection");
    // Use connection string for custom operations
}
```

### ✅ Multiple Connection Strings

```csharp
[FunctionName("MultipleConnections")]
public static void Run(
    [ServiceBusTrigger("orders", Connection = "ServiceBusConnection")] string message,
    [CosmosDB(databaseName: "orders", containerName: "orders", Connection = "CosmosDBConnection")] IAsyncCollector<dynamic> collector,
    ILogger log)
{
    // Each connection string resolved independently
}
```

## Incorrect Approaches

### ❌ Hardcoding Connection Strings

```csharp
// DON'T DO THIS
var connectionString = "Endpoint=sb://hardcoded.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=hardcoded-key";
```

### ❌ Using Global Variables

```csharp
// DON'T DO THIS
private static readonly string GlobalConnectionString = Environment.GetEnvironmentVariable("ConnectionString");
```

### ❌ Putting Connection Strings in host.json

```json
// DON'T DO THIS
{
  "version": "2.0",
  "connectionStrings": {
    "DatabaseConnection": "Server=tcp://..."
  }
}
```

## Configuration Files

### local.settings.json (Local Development)

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet",
    "ServiceBusConnection": "Endpoint=sb://your-servicebus.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=your-key",
    "CosmosDBConnection": "AccountEndpoint=https://your-cosmosdb.documents.azure.com:443/;AccountKey=your-key;",
    "DatabaseConnection": "Server=tcp:your-sql-server.database.windows.net,1433;Initial Catalog=your-database;Persist Security Info=False;User ID=your-username;Password=your-password;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  }
}
```

### Function App Settings (Azure Deployment)

In the Azure portal, configure these settings in the Function App Configuration:

- `ServiceBusConnection`
- `CosmosDBConnection`
- `DatabaseConnection`

## Best Practices

1. **Use Connection Attribute**: Always use the `Connection` attribute for built-in bindings
2. **Descriptive Names**: Use descriptive names for connection string settings
3. **Environment Variables**: Use `Environment.GetEnvironmentVariable()` for custom scenarios
4. **Never Hardcode**: Never hardcode connection strings in code
5. **Never in host.json**: Never put connection strings in host.json
6. **Security**: Store sensitive connection strings in Azure Key Vault when possible
7. **Validation**: Always validate connection strings are not null or empty

## Common Connection String Types

### Service Bus
```
Endpoint=sb://your-servicebus.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=your-key
```

### Cosmos DB
```
AccountEndpoint=https://your-cosmosdb.documents.azure.com:443/;AccountKey=your-key;
```

### SQL Database
```
Server=tcp:your-sql-server.database.windows.net,1433;Initial Catalog=your-database;Persist Security Info=False;User ID=your-username;Password=your-password;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

### Storage Account
```
DefaultEndpointsProtocol=https;AccountName=your-storage-account;AccountKey=your-key;EndpointSuffix=core.windows.net
```

## Exam Tips

- The framework automatically binds connection strings from app settings
- Use `Connection = "SettingName"` in function parameters
- `local.settings.json` is for local development only
- Function App settings are for Azure deployment
- `host.json` is for runtime configuration, not connection strings
- Global variables work but are not recommended for security reasons

## Troubleshooting

### Connection String Not Found
- Verify the setting name matches exactly
- Check local.settings.json for local development
- Check Function App settings for Azure deployment
- Ensure the setting is in the Values section

### Connection String Format
- Verify the connection string format is correct
- Check for missing semicolons or quotes
- Ensure all required parameters are included

### Security Issues
- Never commit local.settings.json with real connection strings
- Use Azure Key Vault for sensitive connection strings
- Rotate connection string keys regularly
