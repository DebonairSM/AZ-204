# Azure MCP Server Usage Guide for Cursor

## Overview
This guide provides instructions for using the Azure MCP servers installed in this workspace. The servers provide direct access to Azure services without context switching.

## Available MCP Servers

### 1. Azure MCP Server (`mcp_azure_*`)
Provides comprehensive Azure service management capabilities.

### 2. Context7 MCP Server (`mcp_context7_*`)
Provides up-to-date documentation for libraries and frameworks.

## When to Use Azure MCP Server

### Resource Discovery and Management
- **Use when**: Need to explore Azure subscriptions, resource groups, or specific services
- **Tools**: `mcp_azure_azmcp-subscription-list`, `mcp_azure_azmcp-group-list`
- **Example scenarios**:
  - "List all my Azure subscriptions"
  - "Show me resource groups in subscription X"
  - "What storage accounts do I have?"

### Storage Operations
- **Use when**: Working with Azure Storage (blobs, tables, containers)
- **Tools**: `mcp_azure_azmcp-storage-*` functions
- **Example scenarios**:
  - "List containers in my storage account"
  - "Show me blobs in container X"
  - "Get details about storage container Y"

### Database Operations
- **Use when**: Working with Cosmos DB
- **Tools**: `mcp_azure_azmcp-cosmos-*` functions
- **Example scenarios**:
  - "List databases in my Cosmos DB account"
  - "Show containers in database X"
  - "Execute SQL query against Cosmos DB"

### Monitoring and Logging
- **Use when**: Need to query logs or monitor Azure resources
- **Tools**: `mcp_azure_azmcp-monitor-*` functions
- **Example scenarios**:
  - "Query recent logs from Log Analytics workspace"
  - "Show error logs from the last 24 hours"
  - "List tables in my Log Analytics workspace"

### Search Operations
- **Use when**: Working with Azure AI Search
- **Tools**: `mcp_azure_azmcp-search-*` functions
- **Example scenarios**:
  - "List search indexes in my service"
  - "Query search index X for term Y"
  - "Get index definition for search index Z"

### Configuration Management
- **Use when**: Managing App Configuration settings
- **Tools**: `mcp_azure_azmcp-appconfig-*` functions
- **Example scenarios**:
  - "List all key-value pairs in App Configuration"
  - "Set configuration value for key X"
  - "Lock configuration setting Y"

### Azure CLI Operations
- **Use when**: Need to execute Azure CLI commands
- **Tools**: `mcp_azure_azmcp-extension-az`, `mcp_azure_azmcp-extension-azd`
- **Example scenarios**:
  - "Run Azure CLI command to list resources"
  - "Execute Azure Developer CLI command for deployment"

## When to Use Context7 MCP Server

### Library Documentation
- **Use when**: Need up-to-date documentation for libraries/frameworks
- **Tools**: `mcp_context7_resolve-library-id`, `mcp_context7_get-library-docs`
- **Example scenarios**:
  - "Get documentation for React hooks"
  - "Show me Next.js routing documentation"
  - "Find documentation for Azure SDK"

## Authentication Requirements

### Azure MCP Server
- Requires Azure CLI authentication or managed identity
- Ensure you're logged in: `az login`
- For specific subscriptions, provide subscription ID/name
- Authentication methods supported:
  - `credential` (Azure CLI/managed identity) - **Recommended**
  - `key` (access key)
  - `connectionString`

### Context7 MCP Server
- No authentication required
- Works with public library documentation

## Best Practices

### 1. Always Specify Required Parameters
- **Subscription**: Always provide subscription ID or name for Azure operations
- **Resource Names**: Provide specific account names, workspace names, etc.
- **Authentication**: Use `credential` method unless specific key/connection string needed

### 2. Use Appropriate Retry Settings
- Set reasonable retry parameters for network operations
- Default retry settings are usually sufficient

### 3. Handle Errors Gracefully
- If a command fails, retry with improved parameters
- Check authentication status if operations fail
- Verify resource names and permissions

### 4. Batch Operations When Possible
- Use list operations before specific queries
- Combine related operations in single requests

## Common Use Cases for AZ-204 Exam Preparation

### 1. Exploring Azure Services
```
"List all my Azure subscriptions and show me what services are available"
```

### 2. Hands-on Storage Practice
```
"Show me my storage accounts and list containers in the first one"
```

### 3. Database Query Practice
```
"List my Cosmos DB accounts and show me databases in the first account"
```

### 4. Monitoring Practice
```
"Query recent logs from my Log Analytics workspace"
```

### 5. Configuration Management
```
"Show me all App Configuration stores and their key-value pairs"
```

## Error Handling

### Common Issues
1. **Authentication Errors**: Ensure Azure CLI is logged in
2. **Permission Errors**: Verify you have access to the subscription/resource
3. **Resource Not Found**: Double-check resource names and subscription
4. **Network Timeouts**: Increase timeout settings if needed

### Troubleshooting Steps
1. Verify authentication: `az account show`
2. Check subscription access: `az account list`
3. Verify resource names and locations
4. Check network connectivity

## Integration with Development Workflow

### For Code Development
- Use Azure MCP to verify resource states before coding
- Query logs to debug application issues
- Check configuration values during development

### For Exam Preparation
- Practice with real Azure resources
- Explore service capabilities hands-on
- Test different scenarios and configurations

### For Documentation
- Use Context7 to get current library documentation
- Verify API changes and new features
- Get code examples for specific libraries

## Security Considerations

- Never hardcode credentials in code
- Use managed identities when possible
- Follow principle of least privilege
- Regularly rotate access keys
- Monitor access logs for unusual activity

## Performance Tips

- Use specific filters in queries to limit results
- Set appropriate limits on list operations
- Cache frequently accessed data
- Use parallel operations when possible
- Monitor API rate limits

---

**Note**: This guide should be updated as new MCP server capabilities are added or when Azure services change their APIs.

