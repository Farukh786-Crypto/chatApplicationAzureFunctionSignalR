using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace Chat.Functions.Models
{
    public class FunctionOutputResponse
    {
        [SignalROutput(
      HubName = "chatHub",
      ConnectionStringSetting = "AzureSignalRConnectionString")]
        public SignalRMessageAction? SignalRMessage { get; set; }

        public HttpResponseData? HttpResponse { get; set; }
    }
}
