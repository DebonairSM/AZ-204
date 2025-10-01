# AZ-204 Comprehensive Sample Application - AI Assistant Guide

## Project Overview
This is an **AZ-204 exam preparation codebase** featuring a multi-tenant SaaS platform called "CloudTech Solutions" that demonstrates every Azure service covered in the AZ-204 exam. The application is designed to run **entirely locally** using Azure emulators and Docker containers - no cloud deployment required.

## Architecture & Service Boundaries
- **Functions**: `src/functions/CloudTechSolutions.Functions/` - Serverless processing with comprehensive trigger examples
- **Web App**: `src/web-app/CloudTechSolutions.WebApp/` - ASP.NET Core Razor Pages application
- **Containers**: `src/containers/` - Microservices (document-processor, image-optimizer, data-exporter)
- **Infrastructure**: `infrastructure/` - ARM templates and Bicep modules for learning IaC patterns
- **Documentation**: `docs/` - Extensive exam study materials and implementation guides

## Critical Development Patterns

### Function Development (Primary Focus)
Functions in `CloudTechSolutions.Functions/` follow **exam-focused documentation patterns**:
- Every function includes detailed `/// <summary>` comments explaining AZ-204 exam concepts
- Comments include "KEY EXAM CONCEPTS", "EXAM SCENARIOS", and "IMPORTANT FOR EXAM" sections
- Example from `DailyReportProcessor.cs`: Timer triggers with CRON expressions for business scenarios
- Example from `CustomerAPI.cs`: HTTP triggers with authorization levels and REST API patterns

### Project Structure Convention
- Functions use underscores in project names: `CloudTechSolutions_Functions.csproj`
- All Azure Function triggers are demonstrated: HTTP, Timer, Blob, Service Bus, Event Hub, Cosmos DB Change Feed
- Infrastructure templates are organized by service: separate ARM/Bicep files for each Azure service

### Local Development Workflow
**Essential Commands** (from `docs/AZ-204-COMPREHENSIVE-SAMPLE-APP.md`):
```bash
# Start all Azure emulators via Docker Compose
docker-compose up -d

# Functions local development
func start --csharp

# Template validation workflow
az deployment group validate --template-file infrastructure/arm-templates/main-template.json
az deployment group what-if --template-file infrastructure/arm-templates/main-template.json
```

### Infrastructure as Code Patterns
- **ARM Templates**: Located in `infrastructure/arm-templates/` with parameter files for dev/staging/prod
- **Bicep Modules**: Modular approach in `infrastructure/bicep/modules/` - one file per Azure service
- **Validation Scripts**: PowerShell scripts in `deployment-scripts/` for template testing

## Integration Points
- **Emulator Dependencies**: All services use local emulators (Azurite, Cosmos DB Emulator, Service Bus Emulator)
- **Cross-Function Communication**: Via Service Bus queues and Cosmos DB change feeds
- **Container Orchestration**: Docker Compose configuration for local service mesh simulation

## Study Material Context
When working on code, reference the extensive documentation in `docs/`:
- `AZ-204-COMPREHENSIVE-SAMPLE-APP.md` - Complete implementation guide with exam focus
- `STUDY-PLAN.md` - Maps code examples to specific exam domains
- `HANDS-ON-LABS.md` - Step-by-step lab instructions for each service

## Key Files for Understanding
- `src/functions/CloudTechSolutions.Functions/*.cs` - Comprehensive Azure Functions examples with exam annotations
- `docs/AZ-204-COMPREHENSIVE-SAMPLE-APP.md` - Lines 346-500 contain local development setup
- `infrastructure/bicep/modules/` - Demonstrates IaC best practices for each Azure service
- `AZ-204.sln` - Solution structure shows multi-project organization pattern

## Build & Test Patterns
- Solution uses .NET 8.0 with Azure Functions v4
- Projects target local development with emulator connection strings
- No cloud dependencies - everything runs locally for cost-effective learning