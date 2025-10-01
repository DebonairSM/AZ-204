# AZ-204 Comprehensive Sample Application

## Overview

This document outlines a comprehensive sample application that demonstrates every Azure resource and service covered in the AZ-204 exam. The application is designed as a multi-tenant SaaS platform that showcases all major Azure services through practical, hands-on examples.

**Important**: This application is designed to run locally using Azure emulators, Docker containers, and local development tools. No Azure cloud deployment is required, making it cost-effective for learning and development.

## Application Architecture

### Core Application: "CloudTech Solutions" - Multi-Tenant SaaS Platform

A comprehensive business management platform that includes:
- Customer relationship management
- Inventory tracking
- Order processing
- Analytics and reporting
- Document management
- Real-time notifications
- Multi-tenant architecture

## Azure Services Implementation

### 1. Compute Services

#### Azure App Service
- **Purpose**: Host the main web application
- **Implementation**: ASP.NET Core web app with multiple deployment slots
- **Features Demonstrated**:
  - Staging and production slots
  - Auto-scaling rules
  - Custom domains and SSL certificates
  - Application settings management
  - Health checks and monitoring

#### Azure Functions
- **Purpose**: Serverless processing for various business operations
- **Implementation**: Multiple function apps with different triggers
- **Functions Included**:
  - HTTP-triggered API endpoints
  - Timer-triggered batch processing
  - Blob-triggered file processing
  - Service Bus-triggered message processing
  - Event Hub-triggered real-time processing
  - Cosmos DB change feed processing

#### Azure Container Instances
- **Purpose**: Run containerized microservices
- **Implementation**: Docker containers for specialized services
- **Services**:
  - Document processing service
  - Image optimization service
  - Data export service

#### Azure Kubernetes Service (AKS)
- **Purpose**: Container orchestration for complex microservices
- **Implementation**: Multi-container application deployment
- **Features**:
  - Service mesh with Istio
  - Ingress controllers
  - Horizontal pod autoscaling
  - Secrets management
  - ConfigMaps

### 2. Storage Services

#### Azure Blob Storage
- **Purpose**: Store unstructured data (documents, images, backups)
- **Implementation**: Multiple storage accounts with different access tiers
- **Features**:
  - Hot, cool, and archive access tiers
  - Shared Access Signatures (SAS)
  - Blob lifecycle management
  - Static website hosting
  - CDN integration

#### Azure Cosmos DB
- **Purpose**: Global NoSQL database for application data
- **Implementation**: Multiple APIs and consistency levels
- **Features**:
  - SQL API with multiple consistency levels
  - MongoDB API for document storage
  - Table API for key-value storage
  - Gremlin API for graph data
  - Change feed processing
  - Global distribution
  - Serverless capacity mode

#### Azure SQL Database
- **Purpose**: Relational data storage for transactional operations
- **Implementation**: Multiple databases with different service tiers
- **Features**:
  - Single database and elastic pools
  - Read replicas
  - Automatic tuning
  - Advanced threat protection
  - Always Encrypted

#### Azure Storage Tables
- **Purpose**: Simple key-value storage for metadata
- **Implementation**: Table service for configuration and logging data

### 3. Security Services

#### Azure Key Vault
- **Purpose**: Secure storage of secrets, keys, and certificates
- **Implementation**: Multiple vaults for different environments
- **Features**:
  - Secret management
  - Key management and rotation
  - Certificate management
  - Access policies and RBAC
  - Soft delete and purge protection

#### Azure Active Directory (Entra ID)
- **Purpose**: Identity and access management
- **Implementation**: Multi-tenant authentication
- **Features**:
  - User and group management
  - Application registration
  - OAuth 2.0 and OpenID Connect
  - Conditional access policies
  - Multi-factor authentication

#### Azure AD B2C
- **Purpose**: Customer identity management
- **Implementation**: Custom authentication flows
- **Features**:
  - Social identity providers
  - Custom user flows
  - Multi-factor authentication
  - Custom branding

#### Managed Identities
- **Purpose**: Secure service-to-service authentication
- **Implementation**: Both system-assigned and user-assigned identities
- **Usage**:
  - App Service to Key Vault access
  - Functions to Cosmos DB access
  - AKS pods to Azure services access

#### App Configuration
- **Purpose**: Centralized configuration management
- **Implementation**: Feature flags and application settings
- **Features**:
  - Feature flags with targeting
  - Key-value configuration
  - Point-in-time snapshots
  - Integration with Key Vault

### 4. Messaging Services

#### Azure Service Bus
- **Purpose**: Reliable messaging for business processes
- **Implementation**: Queues and topics for different scenarios
- **Features**:
  - Service Bus queues for point-to-point messaging
  - Service Bus topics for publish-subscribe
  - Message sessions for ordered processing
  - Dead letter queues
  - Message filtering and routing

#### Azure Event Grid
- **Purpose**: Event-driven architecture
- **Implementation**: Custom topics and system topics
- **Features**:
  - Custom event topics
  - System event topics (Blob, Cosmos DB, etc.)
  - Event subscriptions with filters
  - Webhook and Azure function destinations

#### Azure Event Hubs
- **Purpose**: High-throughput event streaming
- **Implementation**: Real-time data ingestion
- **Features**:
  - Multiple partitions for scalability
  - Consumer groups for different processing
  - Capture to Blob storage
  - Kafka compatibility

#### Azure Storage Queues
- **Purpose**: Simple, cost-effective messaging
- **Implementation**: Basic message queuing for simple scenarios

### 5. Monitoring and Analytics

#### Application Insights
- **Purpose**: Application performance monitoring
- **Implementation**: Comprehensive telemetry collection
- **Features**:
  - Custom events and metrics
  - Distributed tracing
  - Performance counters
  - Availability tests
  - Smart alerts

#### Azure Monitor
- **Purpose**: Infrastructure and service monitoring
- **Implementation**: Metrics and log collection
- **Features**:
  - Activity logs
  - Resource metrics
  - Custom metrics
  - Alert rules and action groups

#### Log Analytics
- **Purpose**: Log analysis and querying
- **Implementation**: KQL queries for insights
- **Features**:
  - Custom log collection
  - KQL query examples
  - Saved searches and workbooks
  - Alert rules based on log queries

### 6. Integration Services

#### API Management
- **Purpose**: API gateway and management
- **Implementation**: API versioning and policies
- **Features**:
  - API versioning
  - Rate limiting and throttling
  - Authentication and authorization
  - Request/response transformation
  - Developer portal

#### Azure Logic Apps
- **Purpose**: Workflow automation
- **Implementation**: Business process automation
- **Features**:
  - Connector-based workflows
  - Conditional logic
  - Error handling
  - Integration with external services

### 7. Container Services

#### Azure Container Registry
- **Purpose**: Private container registry
- **Implementation**: Store and manage Docker images
- **Features**:
  - Private image repositories
  - Image vulnerability scanning
  - Geo-replication
  - Integration with AKS

### 8. Development and Deployment

#### Azure DevOps
- **Purpose**: CI/CD pipelines
- **Implementation**: Automated deployment pipelines
- **Features**:
  - Build pipelines
  - Release pipelines
  - Artifact management
  - Test integration

#### ARM Templates
- **Purpose**: Infrastructure as Code
- **Implementation**: JSON templates for resource deployment
- **Features**:
  - Parameter management
  - Template linking
  - Resource dependencies
  - Output values
- **Learning Value**: Understand ARM template syntax, parameters, variables, outputs, and deployment patterns

#### Bicep
- **Purpose**: Infrastructure as Code (declarative)
- **Implementation**: Bicep files for resource deployment
- **Features**:
  - Simplified syntax
  - Type safety
  - IntelliSense support
  - Module reusability
- **Learning Value**: Master Bicep syntax, modules, resource references, and deployment strategies

## Project Structure

```
az204-comprehensive-app/
├── infrastructure/
│   ├── arm-templates/
│   │   ├── main-template.json
│   │   ├── app-service-template.json
│   │   ├── cosmos-db-template.json
│   │   ├── key-vault-template.json
│   │   ├── service-bus-template.json
│   │   ├── event-grid-template.json
│   │   ├── event-hubs-template.json
│   │   ├── functions-template.json
│   │   ├── storage-template.json
│   │   ├── monitoring-template.json
│   │   ├── parameters/
│   │   │   ├── dev.parameters.json
│   │   │   ├── staging.parameters.json
│   │   │   └── prod.parameters.json
│   │   └── linked-templates/
│   ├── bicep/
│   │   ├── main.bicep
│   │   ├── modules/
│   │   │   ├── app-service.bicep
│   │   │   ├── cosmos-db.bicep
│   │   │   ├── key-vault.bicep
│   │   │   ├── service-bus.bicep
│   │   │   ├── event-grid.bicep
│   │   │   ├── event-hubs.bicep
│   │   │   ├── functions.bicep
│   │   │   ├── storage.bicep
│   │   │   └── monitoring.bicep
│   │   ├── parameters/
│   │   │   ├── dev.bicepparam
│   │   │   ├── staging.bicepparam
│   │   │   └── prod.bicepparam
│   │   └── outputs/
│   └── deployment-scripts/
│       ├── deploy-arm.ps1
│       ├── deploy-bicep.ps1
│       └── validate-templates.ps1
├── src/
│   ├── web-app/ (ASP.NET Core)
│   ├── functions/ (Azure Functions)
│   ├── containers/
│   │   ├── document-processor/
│   │   ├── image-optimizer/
│   │   └── data-exporter/
│   └── kubernetes/
│       ├── manifests/
│       └── helm-charts/
├── scripts/
│   ├── deployment/
│   ├── monitoring/
│   └── utilities/
├── docs/
│   ├── architecture/
│   ├── deployment/
│   └── troubleshooting/
└── tests/
    ├── unit/
    ├── integration/
    └── load/
```

## Implementation Phases

### Phase 1: Local Environment Setup (Week 1)
1. **Docker Environment Setup**
   - Install Docker Desktop
   - Create docker-compose.yml for all emulators
   - Set up local development environment

2. **Core Storage Emulators**
   - Start Cosmos DB emulator container
   - Configure Azurite for blob and queue storage
   - Set up local SQL Server container

3. **Basic Compute Setup**
   - Configure local App Service development
   - Set up Azure Functions local development
   - Create local container registry

### Phase 2: Security and Identity (Week 2)
1. **Key Vault Local Configuration**
   - Set up Azure Key Vault CLI for local development
   - Store connection strings and secrets locally
   - Configure local access policies

2. **Authentication Setup**
   - Configure local Azure AD application
   - Set up local Azure AD B2C simulation
   - Implement managed identity patterns

3. **App Configuration**
   - Set up local configuration management
   - Implement feature flags locally
   - Configure local Key Vault integration

### Phase 3: Messaging and Events (Week 3)
1. **Service Bus Local Implementation**
   - Set up Service Bus emulator
   - Create queues and topics locally
   - Implement message processing
   - Set up dead letter handling

2. **Event Grid Local Setup**
   - Simulate custom topics locally
   - Configure event subscriptions
   - Implement event handlers

3. **Event Hubs Local Configuration**
   - Set up local event streaming
   - Implement data ingestion locally
   - Configure consumer groups

### Phase 4: Monitoring and Analytics (Week 4)
1. **Application Insights Local**
   - Configure local telemetry collection
   - Set up custom events and metrics
   - Implement distributed tracing locally

2. **Azure Monitor Local**
   - Configure local alert rules
   - Set up local action groups
   - Create local dashboards

3. **Log Analytics Local**
   - Set up local log collection
   - Create KQL queries for local data
   - Build local workbooks

### Phase 5: Advanced Features (Week 5)
1. **Local Container Orchestration**
   - Set up local Kubernetes cluster (minikube/kind)
   - Configure local ingress controllers
   - Set up local service mesh

2. **API Management Local**
   - Create local API gateway simulation
   - Configure local policies
   - Set up local developer portal

3. **Logic Apps Local**
   - Create local workflow automations
   - Integrate with local services
   - Set up error handling

### Phase 6: Infrastructure as Code (Week 6)
1. **ARM Templates Development**
   - Create comprehensive ARM templates for all Azure services
   - Implement parameter management and validation
   - Set up template linking and nested deployments
   - **Learning Focus**: ARM template syntax, functions, conditions, loops

2. **Bicep Implementation**
   - Convert ARM templates to Bicep modules
   - Create reusable Bicep modules for each service
   - Implement type safety and IntelliSense
   - **Learning Focus**: Bicep syntax, modules, resource references, deployments

3. **Template Validation and Testing**
   - Validate templates without deployment
   - Test template syntax and logic
   - Practice deployment simulation
   - **Learning Focus**: Template validation, what-if operations, deployment strategies

## Local Development Setup

### Prerequisites
- Docker Desktop (primary requirement)
- .NET SDK 6.0+
- Visual Studio Code with Azure extensions
- Azure Functions Core Tools
- Kubernetes CLI (kubectl) - for AKS local simulation
- Azure CLI (for Azure emulators)

### Local Development Environment

This application runs entirely locally using Azure emulators and Docker containers. No Azure cloud resources are required.

#### 1. Azure Storage Emulator (Azurite)
- **Purpose**: Local blob and queue storage
- **Implementation**: Docker container running Azurite
- **Configuration**: 
  - Connection string: `UseDevelopmentStorage=true`
  - Default endpoints: http://127.0.0.1:10000 (blob), http://127.0.0.1:10001 (queue)

#### 2. Cosmos DB Emulator
- **Purpose**: Local NoSQL database
- **Implementation**: Docker container running Cosmos DB emulator
- **Configuration**:
  - Endpoint: https://localhost:8081
  - Key: C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==

#### 3. Service Bus Emulator
- **Purpose**: Local messaging service
- **Implementation**: Docker container with Service Bus emulator
- **Configuration**:
  - Connection string: UseDevelopmentStorage=true
  - Alternative: Use Azure Service Bus Emulator for Windows

#### 4. Key Vault Local Development
- **Purpose**: Local secrets management
- **Implementation**: Azure Key Vault CLI with local configuration
- **Configuration**: Use Azure CLI with local development settings

#### 5. Docker Compose Setup
- **Purpose**: Orchestrate all local services
- **Implementation**: Single docker-compose.yml file
- **Services**: All Azure emulators in one configuration

```yaml
version: '3.8'
services:
  azurite:
    image: mcr.microsoft.com/azure-storage/azurite
    ports:
      - "10000:10000"  # Blob service
      - "10001:10001"  # Queue service
      - "10002:10002"  # Table service
    volumes:
      - azurite-data:/data
    command: "azurite --blobHost 0.0.0.0 --queueHost 0.0.0.0 --tableHost 0.0.0.0 --location /data --debug /data/debug.log"

  cosmosdb:
    image: mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator
    ports:
      - "8081:8081"
      - "10251:10251"
      - "10252:10252"
      - "10253:10253"
      - "10254:10254"
    environment:
      - AZURE_COSMOS_EMULATOR_PARTITION_COUNT=2
      - AZURE_COSMOS_EMULATOR_ENABLE_DATA_PERSISTENCE=true
    volumes:
      - cosmosdb-data:/data

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    ports:
      - "1433:1433"
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Passw0rd
    volumes:
      - sqlserver-data:/var/opt/mssql

volumes:
  azurite-data:
  cosmosdb-data:
  sqlserver-data:
```

## Infrastructure as Code Learning Examples

### ARM Template Examples

#### Main Template Structure
```json
{
  "$schema": "https://schema.management.azure.com/schemas/2019-04-01/deploymentTemplate.json#",
  "contentVersion": "1.0.0.0",
  "parameters": {
    "environment": {
      "type": "string",
      "allowedValues": ["dev", "staging", "prod"],
      "defaultValue": "dev"
    },
    "appName": {
      "type": "string",
      "defaultValue": "[concat('cloudtech-', parameters('environment'))]"
    }
  },
  "variables": {
    "resourceGroupName": "[resourceGroup().name]",
    "location": "[resourceGroup().location]",
    "appServicePlanName": "[concat(parameters('appName'), '-plan')]",
    "appServiceName": "[concat(parameters('appName'), '-app')]",
    "cosmosDbName": "[concat(parameters('appName'), '-cosmos')]",
    "storageAccountName": "[concat(replace(parameters('appName'), '-', ''), 'storage')]"
  },
  "resources": [
    // Resource definitions here
  ],
  "outputs": {
    "appServiceUrl": {
      "type": "string",
      "value": "[reference('Microsoft.Web/sites/appServiceName').defaultHostName]"
    }
  }
}
```

#### Key Learning Points:
- **Parameters**: Environment-specific configuration
- **Variables**: Computed values and naming conventions
- **Resources**: All Azure services as code
- **Outputs**: Deployment results and references
- **Functions**: ARM template functions for dynamic values

### Bicep Module Examples

#### App Service Module (app-service.bicep)
```bicep
@description('The name of the App Service')
param appName string

@description('The location for all resources')
param location string = resourceGroup().location

@description('The App Service Plan SKU')
param sku string = 'F1'

@description('Application settings')
param appSettings object = {}

resource appServicePlan 'Microsoft.Web/serverfarms@2022-03-01' = {
  name: '${appName}-plan'
  location: location
  sku: {
    name: sku
  }
  properties: {}
}

resource appService 'Microsoft.Web/sites@2022-03-01' = {
  name: appName
  location: location
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      appSettings: [
        for setting in appSettings {
          name: setting.key
          value: setting.value
        }
      ]
    }
  }
}

output appServiceId string = appService.id
output appServiceUrl string = appService.properties.defaultHostName
```

#### Key Learning Points:
- **Type Safety**: Bicep provides compile-time validation
- **Modules**: Reusable components
- **Loops**: Dynamic resource creation
- **References**: Resource dependencies
- **IntelliSense**: IDE support for development

### Template Validation and Testing

#### PowerShell Deployment Script
```powershell
# Validate ARM Template
az deployment group validate \
  --resource-group "rg-cloudtech-dev" \
  --template-file "infrastructure/arm-templates/main-template.json" \
  --parameters "infrastructure/arm-templates/parameters/dev.parameters.json"

# What-if Deployment (Preview Changes)
az deployment group what-if \
  --resource-group "rg-cloudtech-dev" \
  --template-file "infrastructure/arm-templates/main-template.json" \
  --parameters "infrastructure/arm-templates/parameters/dev.parameters.json"

# Deploy Template
az deployment group create \
  --resource-group "rg-cloudtech-dev" \
  --template-file "infrastructure/arm-templates/main-template.json" \
  --parameters "infrastructure/arm-templates/parameters/dev.parameters.json"
```

#### Key Learning Points:
- **Validation**: Check template syntax before deployment
- **What-if**: Preview changes without applying them
- **Deployment**: Actual resource creation
- **Error Handling**: Understanding deployment failures

### Infrastructure as Code Learning Objectives

#### ARM Templates Mastery
1. **Template Structure**: Parameters, variables, resources, outputs
2. **ARM Functions**: String, numeric, array, object functions
3. **Resource Dependencies**: dependsOn, reference functions
4. **Conditional Logic**: Conditions for environment-specific resources
5. **Loops**: copyIndex for multiple resource instances
6. **Template Linking**: Nested and linked templates
7. **Parameter Files**: Environment-specific configurations

#### Bicep Mastery
1. **Bicep Syntax**: Simplified ARM template syntax
2. **Modules**: Creating and using reusable modules
3. **Type Safety**: Compile-time validation and IntelliSense
4. **Resource References**: Cross-resource dependencies
5. **Loops and Conditions**: Dynamic resource creation
6. **Outputs**: Sharing values between modules
7. **Deployment Strategies**: Incremental vs complete deployments

#### Deployment Patterns
1. **Environment Promotion**: Dev → Staging → Production
2. **Blue-Green Deployments**: Zero-downtime deployments
3. **Rollback Strategies**: Reverting failed deployments
4. **Resource Tagging**: Consistent resource organization
5. **Cost Management**: Resource sizing and optimization

### Complete Template Coverage

#### ARM Templates for Each Service
1. **app-service-template.json**: App Service Plan, Web App, Deployment Slots
2. **cosmos-db-template.json**: Cosmos DB Account, Databases, Containers
3. **key-vault-template.json**: Key Vault, Access Policies, Secrets
4. **service-bus-template.json**: Service Bus Namespace, Queues, Topics
5. **event-grid-template.json**: Event Grid Topics, Event Subscriptions
6. **event-hubs-template.json**: Event Hub Namespace, Event Hubs
7. **functions-template.json**: Function App, App Service Plan
8. **storage-template.json**: Storage Account, Blob Containers, Queues
9. **monitoring-template.json**: Application Insights, Log Analytics, Alerts

#### Bicep Modules for Each Service
1. **app-service.bicep**: App Service with deployment slots
2. **cosmos-db.bicep**: Cosmos DB with multiple APIs
3. **key-vault.bicep**: Key Vault with managed identity access
4. **service-bus.bicep**: Service Bus with queues and topics
5. **event-grid.bicep**: Event Grid with custom topics
6. **event-hubs.bicep**: Event Hubs with consumer groups
7. **functions.bicep**: Function App with multiple triggers
8. **storage.bicep**: Storage account with all service types
9. **monitoring.bicep**: Complete monitoring solution

#### Template Validation Scripts
```powershell
# validate-all-templates.ps1
$templates = @(
    "app-service-template.json",
    "cosmos-db-template.json",
    "key-vault-template.json",
    "service-bus-template.json",
    "event-grid-template.json",
    "event-hubs-template.json",
    "functions-template.json",
    "storage-template.json",
    "monitoring-template.json"
)

foreach ($template in $templates) {
    Write-Host "Validating $template..."
    az deployment group validate `
        --resource-group "rg-cloudtech-dev" `
        --template-file "infrastructure/arm-templates/$template" `
        --parameters "infrastructure/arm-templates/parameters/dev.parameters.json"
}
```

#### Bicep Deployment Script
```powershell
# deploy-bicep.ps1
az deployment group create `
    --resource-group "rg-cloudtech-dev" `
    --template-file "infrastructure/bicep/main.bicep" `
    --parameters "infrastructure/bicep/parameters/dev.bicepparam"
```

## Testing Strategy

### Unit Testing
- Test individual Azure service integrations
- Mock external dependencies
- Validate configuration and connection logic

### Integration Testing
- Test service-to-service communication
- Validate message flow through Service Bus
- Test event processing through Event Grid

### Load Testing
- Use Azure Load Testing for performance validation
- Test auto-scaling behavior
- Validate Event Hubs throughput

### End-to-End Testing
- Test complete business workflows
- Validate multi-tenant isolation
- Test disaster recovery scenarios

## Cost Optimization

### Local Development Environment
- **Zero Azure costs**: All services run locally using emulators
- **Docker resource management**: Optimize container resource usage
- **Local storage management**: Efficient local file system usage

### Production Considerations (Future Reference)
- Implement proper resource sizing when deploying to Azure
- Use reserved instances for predictable workloads
- Set up cost alerts and budgets for cloud deployment

## Security Best Practices

### Local Development Security
- **Identity and Access Management**: Simulate managed identities locally
- **Data Protection**: Use local encryption for sensitive data
- **Network Security**: Configure local firewall rules and network isolation

### Production Security (Future Reference)
- Use managed identities wherever possible
- Implement least privilege access
- Regular access review and cleanup
- Encrypt data at rest and in transit
- Use Azure Key Vault for all secrets
- Implement proper backup and recovery
- Use private endpoints where appropriate
- Implement network security groups
- Configure firewall rules

## Monitoring and Alerting

### Local Application Performance
- Set up local Application Insights simulation
- Monitor key business metrics locally
- Implement custom local dashboards

### Local Infrastructure Monitoring
- Monitor local resource utilization
- Set up local health checks
- Implement local logging and monitoring

### Local Security Monitoring
- Monitor local authentication failures
- Track access to sensitive resources locally
- Implement local security incident response

## Troubleshooting Guide

### Common Local Development Issues
1. **Authentication Problems**
   - Check local managed identity simulation
   - Validate local Key Vault configuration
   - Review local Azure AD app registrations

2. **Messaging Issues**
   - Check local Service Bus emulator connection
   - Validate message serialization
   - Review local dead letter queues

3. **Storage Problems**
   - Check local emulator connection strings
   - Validate local SAS token permissions
   - Review local storage account configuration

4. **Docker Issues**
   - Check Docker container health
   - Validate docker-compose configuration
   - Review container resource allocation

5. **Local Deployment Issues**
   - Check ARM template syntax for local deployment
   - Validate parameter values for local environment
   - Review local resource dependencies

## Learning Objectives

By completing this comprehensive sample application, you will gain hands-on experience with:

### Technical Skills
- Deploying and configuring all major Azure services
- Implementing secure authentication and authorization
- Setting up monitoring and alerting
- Creating CI/CD pipelines
- **Managing infrastructure as code with ARM templates**
- **Mastering Bicep for modern infrastructure deployment**
- **Template validation and deployment strategies**

### Architectural Understanding
- When to use different Azure services
- How services integrate with each other
- Best practices for scalability and reliability
- Security considerations for cloud applications
- Cost optimization strategies

### Exam Preparation
- Practical experience with all AZ-204 exam domains
- Understanding of service selection criteria
- Knowledge of implementation patterns
- Troubleshooting common issues
- Performance optimization techniques
- **ARM template syntax and functions mastery**
- **Bicep development and deployment expertise**
- **Infrastructure as Code best practices**

## Quick Start Guide

### Getting Started (No Azure Subscription Required)
1. **Install Docker Desktop**: Primary requirement for running all emulators
2. **Clone the repository**: Get the sample application code
3. **Run docker-compose up**: Start all Azure emulators locally
4. **Follow Phase 1**: Set up the local development environment
5. **Build and run**: Start developing with zero Azure costs

### Next Steps
1. **Start with Phase 1**: Set up the local foundation services
2. **Follow the implementation phases**: Progress through each week systematically
3. **Document your learnings**: Keep notes on challenges and solutions
4. **Practice with variations**: Try different configurations and approaches
5. **Take practice exams**: Use your practical experience to answer exam questions

This comprehensive sample application provides a complete learning path for AZ-204 certification while building a real-world understanding of Azure services and their integration patterns - all running locally with zero cloud costs.
