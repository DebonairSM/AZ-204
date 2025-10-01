# AZ-204 Study Plan

## 1. Develop Azure Compute Solutions (25-30%)

### Azure App Service Web Apps
- **Key Concepts**: Deployment slots, continuous deployment, scaling, custom domains
- **Hands-on Practice**:
  - Deploy ASP.NET Core API to App Service
  - Configure deployment slots for blue-green deployment
  - Set up auto-scaling rules
  - Configure custom domains and SSL certificates

### Azure Functions
- **Key Concepts**: Triggers (HTTP, Queue, Blob, Timer), bindings, scaling plans
- **Scaling Plans**:
  - **Consumption**: Pay per execution, auto-scaling, cold start delays
  - **Premium**: Pre-warmed instances, VNet integration, longer timeouts
  - **Dedicated**: Always-on, full control, custom domains
- **Hands-on Practice**:
  - Create HTTP trigger function
  - Create Queue trigger function with Service Bus
  - Implement retry policies and error handling

### Containerized Solutions
- **Azure Container Instances (ACI)**: Simple container deployment
- **Azure Container Registry (ACR)**: Private container registry
- **Azure Kubernetes Service (AKS)**: Managed Kubernetes
- **Hands-on Practice**:
  - Deploy container to ACI
  - Build and push image to ACR
  - Deploy to AKS cluster

## 2. Develop for Azure Storage (10-15%)

### Blob Storage
- **Access Tiers**: Hot, Cool, Archive
- **Authentication**: Shared Access Signatures (SAS), Azure AD
- **Hands-on Practice**:
  - Upload/download blobs using .NET SDK
  - Generate SAS tokens with specific permissions
  - Implement blob lifecycle management

### Cosmos DB
- **Consistency Models**: Strong, Bounded Staleness, Session, Eventual, Consistent Prefix
- **Partitioning**: Partition key selection strategy
- **Change Feed**: Real-time data processing
- **Hands-on Practice**:
  - Create Cosmos DB account with SQL API
  - Query data using .NET SDK
  - Enable and consume change feed
  - Implement proper partitioning strategy

### Relational Databases
- **Azure SQL Database**: Managed SQL Server
- **Connection Management**: Connection pooling, retry policies
- **Hands-on Practice**:
  - Connect to Azure SQL Database
  - Implement connection pooling
  - Use Entity Framework Core with Azure SQL

## 3. Implement Azure Security (15-20%)

### Managed Identities
- **System-assigned**: Tied to specific Azure resource
- **User-assigned**: Can be assigned to multiple resources
- **Use Cases**: Access Azure services without storing credentials
- **Hands-on Practice**:
  - Enable managed identity for App Service
  - Grant access to Key Vault using managed identity
  - Access storage account using managed identity

### Key Vault
- **Secrets Management**: Store connection strings, API keys
- **Certificate Management**: SSL certificates, code signing
- **Access Policies**: RBAC and access policies
- **Hands-on Practice**:
  - Store secrets in Key Vault
  - Retrieve secrets using .NET SDK
  - Configure automatic secret rotation

### Authentication & Authorization
- **Microsoft Identity Platform**: OAuth 2.0, OpenID Connect
- **MSAL (Microsoft Authentication Library)**: .NET, JavaScript, Python
- **App Registration**: Single-tenant vs multi-tenant
- **Hands-on Practice**:
  - Register application in Azure AD
  - Implement authentication in ASP.NET Core
  - Configure API permissions and consent

### App Configuration
- **Feature Flags**: Toggle features without redeployment
- **Configuration Management**: Centralized app settings
- **Hands-on Practice**:
  - Store configuration in App Configuration
  - Implement feature flags
  - Use managed identity for access

## 4. Monitor, Troubleshoot, and Optimize (10-15%)

### Application Insights
- **Telemetry**: Requests, dependencies, exceptions, traces
- **Custom Events**: Track business metrics
- **Performance Monitoring**: Response times, throughput
- **Hands-on Practice**:
  - Add Application Insights to web app
  - Track custom events and metrics
  - Set up alerts and dashboards

### Log Analytics
- **Kusto Query Language (KQL)**: Query telemetry data
- **Workbooks**: Create custom dashboards
- **Alerts**: Monitor specific conditions
- **Hands-on Practice**:
  - Write KQL queries
  - Create custom workbooks
  - Set up alert rules

### Performance Optimization
- **Scaling**: Vertical vs horizontal scaling
- **Caching**: Redis Cache, CDN
- **Database Optimization**: Indexing, query optimization
- **Hands-on Practice**:
  - Configure auto-scaling rules
  - Implement Redis caching
  - Optimize database queries

## 5. Connect to and Consume Azure Services (25-30%)

### Messaging Services
- **Service Bus**: Enterprise messaging, guaranteed delivery
  - **Queues**: Point-to-point messaging, one-to-one communication
    - Use when: Single consumer per message, ordered processing, dead letter handling
    - Features: FIFO ordering, message sessions, duplicate detection, auto-forwarding
    - Example: Order processing, email notifications, task queues
  - **Topics**: Publish-subscribe messaging, one-to-many communication
    - Use when: Multiple consumers need same message, event broadcasting, decoupled systems
    - Features: Subscriptions with filters, message routing, dead letter queues per subscription
    - Example: Order events to multiple systems, user notifications, audit logging
  - **When to use Service Bus**: Guaranteed delivery, transactions, sessions, enterprise integration
- **Event Grid**: Event-driven architecture, serverless
  - Use when: Event-driven, reactive architecture, HTTP webhooks, serverless integration
- **Event Hubs**: Big data streaming, high throughput
  - Use when: High-throughput data streaming, analytics, IoT data ingestion
- **Storage Queues**: Simple, cost-effective messaging
  - Use when: Simple messaging, cost-effective solution, basic queuing needs

### API Management
- **Import APIs**: OpenAPI/Swagger, SOAP, Azure services
- **Policies**: Rate limiting, authentication, transformation
- **Developer Portal**: API documentation and testing
- **Hands-on Practice**:
  - Import OpenAPI definition
  - Apply rate limiting policies
  - Configure authentication policies

### SDKs and REST APIs
- **Azure SDKs**: .NET, Python, Java, JavaScript
- **REST APIs**: Direct HTTP calls to Azure services
- **GraphQL**: Alternative to REST APIs
- **Hands-on Practice**:
  - Use Azure SDK for storage operations
  - Make direct REST API calls
  - Implement GraphQL endpoints

## 6. Deploy Azure Resources (10-15%)

### ARM Templates
- **JSON Syntax**: Resources, parameters, variables, outputs
- **Template Functions**: Built-in functions for dynamic values
- **Linked Templates**: Modular template design
- **Hands-on Practice**:
  - Create ARM template for Function App
  - Use parameters and variables
  - Deploy using Azure CLI

### Bicep
- **Simplified Syntax**: More readable than JSON
- **Modules**: Reusable components
- **Compilation**: Bicep compiles to ARM templates
- **Hands-on Practice**:
  - Write Bicep template for web app
  - Use modules for common resources
  - Deploy using Azure CLI

### Deployment Pipelines
- **Azure DevOps**: CI/CD pipelines
- **GitHub Actions**: Automated workflows
- **Azure CLI**: Command-line deployment
- **PowerShell**: Scripted deployments
- **Hands-on Practice**:
  - Create CI/CD pipeline
  - Deploy using GitHub Actions
  - Use Azure CLI for deployments

## Study Strategy

### Week 1: Foundation
- Complete Microsoft Learn modules
- Set up Azure subscription
- Practice basic deployments

### Week 2: Core Services
- Focus on compute and storage
- Complete hands-on labs
- Practice with SDKs

### Week 3: Advanced Topics
- Security and monitoring
- Messaging services
- Performance optimization

### Week 4: Exam Preparation
- Take practice tests
- Review weak areas
- Practice case studies

## Exam Day Tips

1. **Time Management**: ~2 minutes per question
2. **Read Carefully**: Case studies have multiple parts
3. **Eliminate Options**: Rule out obviously wrong answers
4. **Flag Questions**: Skip difficult questions, return later
5. **Review Answers**: Check your work if time permits

## Common Exam Traps

1. **Service Selection**: Know when to use Service Bus vs Event Grid vs Storage Queue
2. **Authentication**: Understand Managed Identity vs Key Vault vs App Configuration
3. **Consistency Models**: Know Cosmos DB consistency trade-offs
4. **Scaling Plans**: Understand Function App scaling plan differences
5. **Retry Policies**: Know messaging retry and dead letter configurations
6. **Bicep Syntax**: Master parameters, variables, resources, outputs

## Resources

### Official Microsoft Resources
- [AZ-204 Learning Path](https://learn.microsoft.com/en-us/certifications/exams/az-204/)
- [Azure Architecture Center](https://docs.microsoft.com/en-us/azure/architecture/)
- [Azure Samples](https://github.com/Azure-Samples)

### Practice Tests
- MeasureUp (Official Microsoft practice tests)
- Whizlabs
- Udemy practice tests

### Additional Learning
- Pluralsight courses
- Udemy courses (Scott Duffy, Alan Rodrigues)
- GitHub repositories with labs



