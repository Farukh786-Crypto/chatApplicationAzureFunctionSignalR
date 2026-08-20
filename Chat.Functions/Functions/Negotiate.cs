using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Extensions.SignalRService;
using System.Net;

namespace Chat.Functions.Functions
{
    public class Negotiate
    {
        [Function("negotiate")]
        public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get")]
        HttpRequestData req,

        [SignalRConnectionInfoInput(
            HubName = "chatHub",
            ConnectionStringSetting = "AzureSignalRConnectionString")]
        string connectionInfo)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteStringAsync(connectionInfo);
            return response;
        }
    }
}
