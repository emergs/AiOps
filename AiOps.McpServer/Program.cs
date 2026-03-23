using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AiOps.McpServer.Tools;
using ModelContextProtocol.Server;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices(services =>
{
    services.AddHttpClient();

    services.AddMcpServer();
    services.AddSingleton<OrderTools>();
});

var app = builder.Build();

await app.RunAsync();
