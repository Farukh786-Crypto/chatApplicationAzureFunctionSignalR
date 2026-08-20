using Chat.Functions.Data;
using Chat.Functions.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Services.AddHttpClient();

var connectionString = Environment.GetEnvironmentVariable("DBConnection");

if(string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("DbConnection is not Configured");
}

builder.Services.AddDbContext<ChatDbContext>(options =>
{
    options.UseMySql(connectionString,ServerVersion.AutoDetect(connectionString));
});

builder.Services.AddSingleton<ContentModerationService>();

builder.Build().Run();
