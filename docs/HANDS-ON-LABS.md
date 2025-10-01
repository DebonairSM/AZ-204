# AZ-204 Hands-On Labs Checklist

## Lab Environment Setup
- [ ] Create Azure subscription (free or pay-as-you-go)
- [ ] Install Azure CLI
- [ ] Install Visual Studio Code with Azure extensions
- [ ] Install .NET SDK
- [ ] Create resource group for labs

## Domain 1: Azure Compute Solutions

### Azure App Service Web Apps
- [ ] Create App Service plan
- [ ] Deploy ASP.NET Core web app
- [ ] Configure deployment slots
- [ ] Set up continuous deployment from GitHub
- [ ] Configure custom domain and SSL
- [ ] Test auto-scaling rules
- [ ] Configure application settings and connection strings

### Azure Functions
- [ ] Create Function App (Consumption plan)
- [ ] Create HTTP trigger function
- [ ] Create Queue trigger function
- [ ] Create Timer trigger function
- [ ] Create Blob trigger function
- [ ] Test different scaling plans (Consumption vs Premium)
- [ ] Implement retry policies and error handling
- [ ] Configure function app settings

### Container Solutions
- [ ] Create Azure Container Registry
- [ ] Build and push Docker image to ACR
- [ ] Deploy container to Azure Container Instances
- [ ] Create Azure Kubernetes Service cluster
- [ ] Deploy application to AKS
- [ ] Configure ingress and services

## Domain 2: Azure Storage

### Blob Storage
- [ ] Create storage account
- [ ] Create containers with different access levels
- [ ] Upload files using Azure Portal
- [ ] Upload/download blobs using .NET SDK
- [ ] Generate SAS tokens with different permissions
- [ ] Configure blob lifecycle management
- [ ] Test different access tiers (Hot, Cool, Archive)

### Cosmos DB
- [ ] Create Cosmos DB account
- [ ] Create database and container
- [ ] Insert sample documents
- [ ] Query data using SQL API
- [ ] Use .NET SDK for CRUD operations
- [ ] Test different consistency levels
- [ ] Enable and consume change feed
- [ ] Configure partitioning strategy

### Azure SQL Database
- [ ] Create Azure SQL Database
- [ ] Connect using SQL Server Management Studio
- [ ] Create sample tables and data
- [ ] Connect using .NET application
- [ ] Implement connection pooling
- [ ] Configure firewall rules
- [ ] Test backup and restore

## Domain 3: Azure Security

### Managed Identities
- [ ] Enable system-assigned managed identity for App Service
- [ ] Create user-assigned managed identity
- [ ] Grant Key Vault access to managed identity
- [ ] Access storage account using managed identity
- [ ] Test authentication without connection strings

### Key Vault
- [ ] Create Key Vault
- [ ] Store secrets (connection strings, API keys)
- [ ] Store certificates
- [ ] Configure access policies
- [ ] Retrieve secrets using .NET SDK
- [ ] Set up automatic secret rotation
- [ ] Configure RBAC for Key Vault

### Authentication
- [ ] Register application in Azure AD
- [ ] Configure authentication in ASP.NET Core
- [ ] Implement MSAL for client applications
- [ ] Test single-tenant vs multi-tenant scenarios
- [ ] Configure API permissions
- [ ] Test token acquisition and validation

### App Configuration
- [ ] Create App Configuration store
- [ ] Store configuration settings
- [ ] Implement feature flags
- [ ] Connect using managed identity
- [ ] Test configuration refresh
- [ ] Configure access policies

## Domain 4: Monitoring and Troubleshooting

### Application Insights
- [ ] Add Application Insights to web application
- [ ] Track custom events and metrics
- [ ] Monitor dependencies and exceptions
- [ ] Create custom dashboards
- [ ] Set up alerts
- [ ] Use Live Metrics Stream
- [ ] Analyze performance data

### Log Analytics
- [ ] Write KQL queries
- [ ] Create custom workbooks
- [ ] Set up alert rules
- [ ] Create saved searches
- [ ] Export data for analysis
- [ ] Configure data retention

### Performance Optimization
- [ ] Configure auto-scaling rules
- [ ] Implement Redis caching
- [ ] Use CDN for static content
- [ ] Optimize database queries
- [ ] Monitor resource utilization
- [ ] Test performance improvements

## Domain 5: Azure Services Integration

### Messaging Services
- [ ] Create Service Bus namespace
- [ ] **Service Bus Queues**:
  - [ ] Create queue with dead letter handling
  - [ ] Send messages to queue
  - [ ] Receive and process messages
  - [ ] Implement message sessions for ordered processing
  - [ ] Configure duplicate detection
  - [ ] Test auto-forwarding between queues
- [ ] **Service Bus Topics**:
  - [ ] Create topic with multiple subscriptions
  - [ ] Configure subscription filters (SQL filters, correlation filters)
  - [ ] Send messages to topic
  - [ ] Receive messages from different subscriptions
  - [ ] Implement dead letter queues per subscription
  - [ ] Test message routing with filters
- [ ] **Service Bus Advanced Features**:
  - [ ] Implement retry policies and error handling
  - [ ] Configure message TTL and expiration
  - [ ] Test transaction support
  - [ ] Implement message deferral and scheduling
- [ ] Create Event Grid topic
- [ ] Subscribe to events
- [ ] Create Event Hub
- [ ] Stream data to Event Hub
- [ ] Create Storage Queue
- [ ] Implement queue operations

### API Management
- [ ] Create API Management instance
- [ ] Import OpenAPI definition
- [ ] Apply rate limiting policies
- [ ] Configure authentication policies
- [ ] Create developer portal
- [ ] Test API endpoints
- [ ] Monitor API usage

### SDKs and REST APIs
- [ ] Use Azure SDK for storage operations
- [ ] Make direct REST API calls
- [ ] Implement GraphQL endpoints
- [ ] Test different authentication methods
- [ ] Handle errors and retries

## Domain 6: Resource Deployment

### ARM Templates
- [ ] Create ARM template for Function App
- [ ] Use parameters and variables
- [ ] Deploy using Azure CLI
- [ ] Create linked templates
- [ ] Test template validation
- [ ] Use template functions

### Bicep
- [ ] Write Bicep template for web app
- [ ] Use modules for common resources
- [ ] Deploy using Azure CLI
- [ ] Compile Bicep to ARM template
- [ ] Use parameters and variables
- [ ] Test Bicep validation

### Deployment Pipelines
- [ ] Create Azure DevOps project
- [ ] Create CI/CD pipeline
- [ ] Deploy using GitHub Actions
- [ ] Use Azure CLI for deployments
- [ ] Configure deployment approvals
- [ ] Test rollback procedures

## Cleanup
- [ ] Delete all created resources
- [ ] Remove resource groups
- [ ] Verify no charges remain

## Lab Notes
Use this section to record important findings, gotchas, and lessons learned:

### Key Insights:
- 

### Common Issues:
- 

### Best Practices Discovered:
- 

### Exam-Relevant Tips:
- 



