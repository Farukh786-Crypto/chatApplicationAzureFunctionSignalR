using Chat.Functions.Data;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Functions.Functions
{
    public class GetPosts
    {
        public readonly ChatDbContext _dbContext;
        public GetPosts(ChatDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [Function("GetPosts")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous,"get", Route = "posts")] HttpRequestData req)
        {
            var posts = await _dbContext.Posts.Where(x=>x.IsApproved).OrderByDescending(x=>x.CreatedAt)
                .ToListAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(posts);
            return response;
        }
    }
}
