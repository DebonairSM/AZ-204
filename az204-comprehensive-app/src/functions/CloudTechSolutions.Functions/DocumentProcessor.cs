using System;
using System.IO;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;

namespace CloudTechSolutions.Functions
{
    /// <summary>
    /// AZ-204 EXAM FOCUS: Blob Storage Trigger Function
    /// 
    /// KEY EXAM CONCEPTS:
    /// 1. Blob Trigger - Automatically executes when files are uploaded/modified in Blob Storage
    /// 2. Path Patterns - Use {name} placeholder to capture blob names dynamically
    /// 3. Stream Processing - Handle large files efficiently using Stream objects
    /// 4. Event-Driven File Processing - Perfect for document workflows
    /// 
    /// EXAM SCENARIOS:
    /// - Document processing pipelines (PDF, Word, Excel)
    /// - Image/video processing and optimization
    /// - Data file ingestion (CSV, JSON, XML)
    /// - Backup and archival workflows
    /// - Content management systems
    /// 
    /// IMPORTANT FOR EXAM:
    /// - Blob triggers fire on CREATE and UPDATE operations
    /// - Use Stream for large files to avoid memory issues
    /// - Path patterns support wildcards and placeholders
    /// - Connection string must be configured in app settings
    /// - Functions scale automatically with blob container activity
    /// </summary>
    public class DocumentProcessor
    {
        [FunctionName("DocumentProcessor")]
        public void Run([BlobTrigger("samples-workitems/{name}", Connection = "")]Stream myBlob, string name, ILogger log)
        {
            // EXAM CONCEPT: Blob trigger parameters
            // - Stream myBlob: The actual file content as a stream
            // - string name: The blob name (captured from path pattern)
            // - Connection: Storage account connection string
            
            log.LogInformation($"C# Blob trigger function Processed blob\n Name:{name} \n Size: {myBlob.Length} Bytes");
            
            // EXAM SCENARIOS: Common blob processing tasks
            try
            {
                // 1. File validation
                if (myBlob.Length == 0)
                {
                    log.LogWarning($"Empty blob detected: {name}");
                    return;
                }
                
                // 2. File type detection based on extension
                var fileExtension = Path.GetExtension(name).ToLower();
                switch (fileExtension)
                {
                    case ".pdf":
                        // EXAM SCENARIO: PDF processing
                        // - Extract text content
                        // - Generate thumbnails
                        // - Validate document structure
                        log.LogInformation($"Processing PDF document: {name}");
                        break;
                        
                    case ".jpg":
                    case ".png":
                    case ".gif":
                        // EXAM SCENARIO: Image processing
                        // - Resize images
                        // - Generate thumbnails
                        // - Apply filters/optimization
                        log.LogInformation($"Processing image file: {name}");
                        break;
                        
                    case ".csv":
                    case ".json":
                    case ".xml":
                        // EXAM SCENARIO: Data file processing
                        // - Parse and validate data
                        // - Transform to different formats
                        // - Load into databases
                        log.LogInformation($"Processing data file: {name}");
                        break;
                        
                    default:
                        log.LogInformation($"Unknown file type: {fileExtension}");
                        break;
                }
                
                // 3. EXAM CONCEPT: Output bindings for processed files
                // You can write processed files to different containers:
                // [Blob("processed-files/{name}", FileAccess.Write)] Stream outputBlob
                
                // 4. EXAM CONCEPT: Database operations
                // Store metadata about processed files in Cosmos DB or SQL Database
                
                // 5. EXAM CONCEPT: Queue messages
                // Send notifications or trigger downstream processes
                
            }
            catch (Exception ex)
            {
                // EXAM TIP: Always handle exceptions in blob processing
                log.LogError(ex, $"Error processing blob {name}: {ex.Message}");
                
                // EXAM SCENARIO: Move failed files to error container
                // This prevents reprocessing and allows manual review
            }
        }
    }
}
