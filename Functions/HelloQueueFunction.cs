using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace SermonNotesFunctionMinimal.Functions
{
    public class HelloQueueFunction
    {
        private readonly ILogger _logger;
        public HelloQueueFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<HelloQueueFunction>();
        }

        [Function("HelloQueue")]
        public void Run([QueueTrigger("hello-queue", Connection = "AzureWebJobsStorage")] string message)
        {
            _logger.LogInformation($"Queue message received: {message}");
        }
    }
}
