using Chat.Functions.Data;
using Grpc.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Functions.Functions
{
    public class DatabaseHealthFunction
    {
        private readonly ChatDbContext _db;
        private readonly ILogger<DatabaseHealthFunction> _logger;

        public DatabaseHealthFunction(ChatDbContext db, ILogger<DatabaseHealthFunction> logger)
        {
            _db = db;
            _logger = logger;
        }

        [Function("DatabaseHealth")]
        public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequest req)
        {
            try
            {
                var canConnect = await _db.Database.CanConnectAsync();

                if(canConnect)
                {
                    return new OkObjectResult(new  
                    {
                        status="healthy",
                        database="connected"
                    });
                }

                return new ObjectResult(new
                {
                    status = "unhealthy",
                    database = "not connected"
                })
                {
                    StatusCode=StatusCodes.Status503ServiceUnavailable
                };
            }
            catch(Exception ex)
            {
                _logger.LogError(ex,"Database connection Failed.");
                return new ObjectResult(new { Status = "unhealthy", database = "connection failed" }) 
                { 
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
    }
}
