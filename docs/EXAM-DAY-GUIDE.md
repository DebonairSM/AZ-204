# AZ-204 Exam Day Guide

## Pre-Exam Preparation

### What to Bring
- [ ] Government-issued photo ID
- [ ] Secondary ID (if required)
- [ ] Confirmation email/letter
- [ ] Water bottle (if allowed)
- [ ] Comfortable clothing

### What NOT to Bring
- [ ] Electronic devices
- [ ] Study materials
- [ ] Food (unless permitted)
- [ ] Backpacks or bags

### Day Before
- [ ] Review key concepts (light review only)
- [ ] Get adequate sleep (7-8 hours)
- [ ] Plan your route to exam center
- [ ] Prepare all required documents
- [ ] Eat a good dinner
- [ ] Avoid cramming

### Morning of Exam
- [ ] Eat a healthy breakfast
- [ ] Arrive 30 minutes early
- [ ] Use restroom before exam
- [ ] Stay hydrated
- [ ] Stay calm and confident

## Exam Strategy

### Time Management
- **Total Time**: 100-120 minutes
- **Questions**: 40-60 questions
- **Time per Question**: ~2 minutes
- **Review Time**: Reserve 10-15 minutes for review

### Question Types and Strategies

#### Multiple Choice Questions
1. **Read the entire question** before looking at options
2. **Identify keywords** in the question
3. **Eliminate obviously wrong answers**
4. **Choose the best answer** from remaining options
5. **Flag for review** if uncertain

#### Case Study Questions
1. **Read the scenario carefully** (often long)
2. **Identify the main requirements**
3. **Look for constraints and limitations**
4. **Consider multiple questions** in the case study
5. **Answer each question independently**

#### Drag and Drop Questions
1. **Understand the sequence** required
2. **Look for logical dependencies** between steps
3. **Consider typical deployment/configuration flows**
4. **Double-check your arrangement** before submitting

#### Code Snippet Questions
1. **Understand what the code should accomplish**
2. **Look for syntax errors** in options
3. **Consider Azure SDK patterns**
4. **Check for proper error handling**
5. **Verify authentication/authorization**

## Common Exam Traps

### Service Selection Traps
- **Service Bus vs Event Grid vs Event Hubs vs Storage Queues**
  - Service Bus: Guaranteed delivery, transactions
    - **Queues**: One-to-one messaging, single consumer, FIFO ordering
    - **Topics**: One-to-many messaging, multiple consumers, message filtering
  - Event Grid: Event-driven, reactive
  - Event Hubs: High throughput streaming
  - Storage Queues: Simple, cost-effective

### Authentication Traps
- **Managed Identity vs Key Vault vs App Configuration**
  - Managed Identity: No stored credentials
  - Key Vault: Secrets and certificates
  - App Configuration: Application settings and feature flags

### Consistency Model Traps
- **Cosmos DB Consistency Levels**
  - Strong: Highest consistency, highest latency
  - Session: Good for user-specific reads
  - Eventual: Lowest latency, eventual consistency

### Scaling Plan Traps
- **Function App Hosting Plans**
  - Consumption: Pay per execution, cold starts
  - Premium: Pre-warmed instances, VNet integration
  - Dedicated: Always-on, full control

## Quick Reference

### Azure Services Decision Matrix

| Scenario | Recommended Service |
|----------|-------------------|
| Guaranteed message delivery | Service Bus |
| One-to-one messaging | Service Bus Queues |
| One-to-many messaging | Service Bus Topics |
| Event-driven architecture | Event Grid |
| High-throughput streaming | Event Hubs |
| Simple messaging | Storage Queues |
| No stored credentials | Managed Identity |
| Secrets management | Key Vault |
| Feature flags | App Configuration |
| Application monitoring | Application Insights |
| Log analysis | Log Analytics |
| API management | API Management |
| Container registry | Azure Container Registry |
| Managed Kubernetes | Azure Kubernetes Service |

### Common SDK Patterns

#### Blob Storage
```csharp
var blobClient = new BlobServiceClient(connectionString);
var containerClient = blobClient.GetBlobContainerClient(containerName);
var blobClient = containerClient.GetBlobClient(blobName);
```

#### Cosmos DB
```csharp
var client = new CosmosClient(connectionString);
var database = client.GetDatabase(databaseName);
var container = database.GetContainer(containerName);
```

#### Service Bus
```csharp
// Service Bus Queue (One-to-one)
var client = new ServiceBusClient(connectionString);
var sender = client.CreateSender(queueName);
var receiver = client.CreateReceiver(queueName);

// Service Bus Topic (One-to-many)
var topicSender = client.CreateSender(topicName);
var subscriptionReceiver = client.CreateReceiver(topicName, subscriptionName);
```

### ARM Template Structure
```json
{
  "$schema": "https://schema.management.azure.com/schemas/2019-04-01/deploymentTemplate.json#",
  "contentVersion": "1.0.0.0",
  "parameters": {},
  "variables": {},
  "resources": [],
  "outputs": {}
}
```

### Bicep Template Structure
```bicep
@description('Resource group name')
param resourceGroupName string

@description('Location for all resources')
param location string = resourceGroup().location

resource storageAccount 'Microsoft.Storage/storageAccounts@2021-09-01' = {
  name: 'st${resourceGroupName}${uniqueString(resourceGroup().id)}'
  location: location
  sku: {
    name: 'Standard_LRS'
  }
  kind: 'StorageV2'
}
```

## Mental Preparation

### Stay Calm
- Take deep breaths if you feel anxious
- Remember you've prepared well
- Focus on one question at a time
- Don't panic if you don't know an answer immediately

### Read Carefully
- Read each question completely
- Look for keywords like "best", "most appropriate", "primary"
- Pay attention to negative words like "not", "except", "never"
- Consider all options before choosing

### Trust Your Preparation
- You've studied the material
- You've practiced with similar questions
- You understand the concepts
- You're ready for this exam

## Post-Exam

### Immediate Actions
- [ ] Don't discuss specific questions with others
- [ ] Take a break and relax
- [ ] Plan your next steps
- [ ] Celebrate your effort

### Results
- **Pass**: Congratulations! Update your resume and LinkedIn
- **Fail**: Review your score report, identify weak areas, reschedule

### Next Steps
- [ ] Update your professional profiles
- [ ] Share your achievement
- [ ] Plan your next certification
- [ ] Apply your new knowledge

## Emergency Contacts

### Exam Center Issues
- Contact the exam center immediately
- Have your confirmation details ready
- Document any issues that occur

### Technical Problems
- Alert the proctor immediately
- Don't try to fix technical issues yourself
- Document the problem for follow-up

## Final Reminders

### You've Got This!
- You've prepared thoroughly
- You understand the concepts
- You've practiced with similar questions
- You're ready to succeed

### Stay Focused
- Read each question carefully
- Manage your time effectively
- Flag questions for review
- Stay calm and confident

### Trust the Process
- The exam is designed to test your knowledge
- You have the skills and knowledge needed
- Believe in your preparation
- You will succeed!



