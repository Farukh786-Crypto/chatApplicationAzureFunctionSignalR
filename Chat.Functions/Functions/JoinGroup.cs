using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Chat.Functions.Functions;

public class JoinGroup
{
    private readonly ILogger<JoinGroup> _logger;

    public JoinGroup(ILogger<JoinGroup> logger)
    {
        _logger = logger;
    }

    [Function("JoinGroup")]
    [SignalROutput(HubName = "chatHub", ConnectionStringSetting = "AzureSignalRConnectionString")]
    public async Task<SignalRGroupAction> Run([HttpTrigger(AuthorizationLevel.Function,"post")] HttpRequestData req)
    {
        _logger.LogInformation("========== JOIN GROUP START ==========");
        try
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            var request = JsonSerializer.Deserialize<JoinGroupRequest>(
            body,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            if (request == null || string.IsNullOrWhiteSpace(request.ConnectionId) ||
                string.IsNullOrWhiteSpace(request.GroupName))
            {
                throw new ArgumentException("ConnectionId and GroupName are Required !!");
            }
            return new SignalRGroupAction(SignalRGroupActionType.Add)
            {
                ConnectionId = request.ConnectionId,
                GroupName = request.GroupName
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
              ex,
              "========== JOIN GROUP FAILED ==========");

            _logger.LogError(
                "Exception Type: {ExceptionType}",
                ex.GetType().FullName);

            _logger.LogError(
                "Exception Message: {ExceptionMessage}",
                ex.Message);

            _logger.LogError(
                "Inner Exception: {InnerException}",
                ex.InnerException?.ToString());

            throw;
        }
       
    }

    public class JoinGroupRequest
    {
        public string ConnectionId { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
    }
}