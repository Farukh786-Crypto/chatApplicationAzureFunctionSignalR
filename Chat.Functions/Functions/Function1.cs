using Chat.Functions.Data;
using Chat.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Chat.Functions.Functions;

public class Function1
{
    private readonly ILogger<Function1> _logger;
    private readonly ChatDbContext _dbContext;
    //private readonly IHttpClientFactory _httpClientFactory;
    //private readonly ContentModerationService _moderationService;
    //ContentModerationService moderationService
    // IHttpClientFactory httpClientFactory
    public Function1(ILogger<Function1> logger, ChatDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
        //_httpClientFactory = httpClientFactory;
        //_moderationService = moderationService;
    }

    [Function("Function1")]
    public async Task<FunctionOutputResponse> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData req)
    {
        try
        {
            _logger.LogInformation("Post received.");
            _logger.LogInformation("========== FUNCTION STARTED ==========");
            // Read Angular Request
            var post = await req.ReadFromJsonAsync<addPost>();
            _logger.LogInformation(
        "Request JSON deserialized. Post is null: {IsNull}",
        post == null);
            if (post == null)
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteAsJsonAsync(new
                {
                    success = false,
                    approved = false,
                    message = "Invalid post data."
                });
                return new FunctionOutputResponse
                {
                    HttpResponse = badResponse
                };
            }
            _logger.LogInformation(
                "Message received: {Message}",
                post?.message);
            _logger.LogInformation("display Name {DisplayName}", post?.displayName);
            _logger.LogInformation("Message {Message}", post?.message);

            if (string.IsNullOrWhiteSpace(post.displayName))
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);

                await badResponse.WriteAsJsonAsync(new
                {
                    success = false,
                    approved = false,
                    message = "Display name is required."
                });

                return new FunctionOutputResponse
                {
                    HttpResponse = badResponse
                };
            }

            // 2. AI moderation will come here later
            // For now, assume the post is approved.
            //var containsUnsafeContent = await _moderationService.containUnsafeContent(post.message);

            //if(containsUnsafeContent)
            //{
            //    _logger.LogWarning("Post rejected because unsafe content was detected.");
            //    var moderationResponse = req.CreateResponse(HttpStatusCode.BadRequest);

            //    await moderationResponse.WriteAsJsonAsync(new
            //    {
            //        success = false,
            //        approved = false,
            //        message = "Your post contains inappropriate content."
            //    });

            //    return moderationResponse;
            //}

            //_logger.LogInformation("Post approved by AI moderation.");
            _logger.LogInformation(
    "Display Name: {DisplayName}",
    post.displayName);

            _logger.LogInformation(
                "Country: {Country}",
                post.country);

            _logger.LogInformation(
                "Conflict Zone: {ConflictZone}",
                post.conflictZone);

            _logger.LogInformation(
                "Message: {Message}",
                post.message);

            var dbPost = new Post
            {
                DisplayName = post.displayName,
                Country = post.country,
                ConflictZone = post.conflictZone,
                Message = post.message,
                Consent = post.consent,
                // currently assum moderation api true
                IsApproved = true,
                CreatedAt = DateTime.UtcNow
            };

            // save to Mysql
            _logger.LogInformation("Attempting to save post to MySQL...");
            await _dbContext.Posts.AddAsync(dbPost);
            _logger.LogInformation("Post added to DbContext. Calling SaveChanges...");
            await _dbContext.SaveChangesAsync();
            _logger.LogInformation(
         "Post saved successfully. Id: {PostId}",
         dbPost.Id);

            _logger.LogInformation("Post saved to database with Id:{PostID}", dbPost.Id);

            // Return HTTP response to Angular
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new
            {
                success = true,
                approved = true,
                post = dbPost
            });

            // Approved → send to SignalR &  RETURN BOTH OUTPUTS
            return new FunctionOutputResponse
            {
                HttpResponse = response,
                SignalRMessage = new SignalRMessageAction("newPost")
                {
                    GroupName = dbPost.ConflictZone,
                    Arguments = new object[]
                    {
                    dbPost
                    }
                }
            };
        }

        catch (Exception ex)
        {
            _logger.LogError(
           ex,
           "========== FUNCTION1 FAILED ==========");

            throw;
        }

    }
}