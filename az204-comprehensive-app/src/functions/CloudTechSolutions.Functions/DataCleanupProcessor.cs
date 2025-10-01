using System;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Extensions.Logging;

namespace CloudTechSolutions.Functions
{
    /// <summary>
    /// AZ-204 EXAM FOCUS: Timer Trigger Function for Data Cleanup
    /// 
    /// KEY EXAM CONCEPTS:
    /// 1. Timer Trigger - Executes functions on a schedule using CRON expressions
    /// 2. CRON Expression - "0 */5 * * * *" = Every 5 minutes
    /// 3. Scheduled Tasks - Perfect for maintenance and cleanup operations
    /// 4. Serverless Scheduling - No need for dedicated servers or cron jobs
    /// 
    /// EXAM SCENARIOS:
    /// - Data cleanup and archival
    /// - Regular maintenance tasks
    /// - Scheduled reports generation
    /// - Cache invalidation
    /// - Database maintenance
    /// - Log file rotation
    /// 
    /// IMPORTANT FOR EXAM:
    /// - CRON format: {second} {minute} {hour} {day} {month} {day-of-week}
    /// - Timer functions run in UTC time zone
    /// - Use TimerInfo for execution context and past due information
    /// - Consider timeouts for long-running cleanup operations
    /// - Implement retry logic for failed cleanup operations
    /// </summary>
    public class DataCleanupProcessor
    {
        [FunctionName("DataCleanupProcessor")]
        public void Run([TimerTrigger("0 */5 * * * *")]TimerInfo myTimer, ILogger log)
        {
            // EXAM CONCEPT: Timer trigger parameters
            // - TimerInfo myTimer: Contains execution context and timing information
            // - CRON Expression: "0 */5 * * * *" = Every 5 minutes at second 0
            
            log.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");
            
            // EXAM SCENARIOS: Common data cleanup tasks
            try
            {
                // 1. EXAM CONCEPT: Check if function is running past due
                if (myTimer.IsPastDue)
                {
                    log.LogWarning("Timer function is running late!");
                }
                
                // 2. EXAM SCENARIO: Clean up old log files
                // - Delete log files older than 30 days
                // - Archive important logs to cold storage
                // - Compress large log files
                
                // 3. EXAM SCENARIO: Database cleanup
                // - Delete expired session data
                // - Remove old audit records
                // - Clean up temporary tables
                // - Purge soft-deleted records
                
                // 4. EXAM SCENARIO: Blob Storage cleanup
                // - Delete temporary files
                // - Move old files to archive tier
                // - Clean up orphaned blobs
                
                // 5. EXAM SCENARIO: Cache cleanup
                // - Clear expired cache entries
                // - Reset application state
                // - Clean up memory caches
                
                // 6. EXAM CONCEPT: Error handling and logging
                log.LogInformation("Data cleanup completed successfully");
                
            }
            catch (Exception ex)
            {
                // EXAM TIP: Always handle exceptions in timer functions
                log.LogError(ex, $"Data cleanup failed: {ex.Message}");
                
                // EXAM SCENARIO: Send alert notifications for failed cleanup
                // - Use Service Bus or Event Grid for notifications
                // - Implement retry logic for critical cleanup tasks
                // - Log detailed error information for troubleshooting
            }
        }
    }
}
