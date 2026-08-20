using Azure.AI.ContentSafety;

namespace Chat.Functions.Services
{
    public class ContentModerationService
    {
        private readonly ContentSafetyClient _client;

        public ContentModerationService()
        {
            var endpoint = Environment.GetEnvironmentVariable("CONTENT_SAFETY_ENDPOINT");
            var key = Environment.GetEnvironmentVariable("CONTENT_SAFETY_KEY");

            if(string.IsNullOrWhiteSpace(endpoint))
            {
                throw new InvalidOperationException("CONTENT_SAFETY_ENDPOINT is not configured.");
            }

            if(string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("CONTENT_SAFETY_KEY is not configured.");
            }

            _client = new ContentSafetyClient(
                    new Uri(endpoint),
                    new Azure.AzureKeyCredential(key)
                );
        }

        public async Task<bool> containUnsafeContent(string message)
        {
            var request = new AnalyzeTextOptions(message);
            var response = await _client.AnalyzeTextAsync(request);

            var result = response.Value;

            foreach(var category in result.CategoriesAnalysis)
            {
                Console.WriteLine($"{category.Category} => Severity: {category.Severity}");

                if(category.Severity >=4)
                {
                    return true;
                }

            }
            return false;
        }
    }
}
