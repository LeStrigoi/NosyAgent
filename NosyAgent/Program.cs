using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NosyAgent.Core.Agent;
using NosyAgent.Core.Providers;
using NosyAgent.Core.Tools;
using NosyAgent.Infrastructure.Providers;

// Compose and run a single execution of MailAgent.
var builder = Host.CreateApplicationBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Register dependencies according to architecture rules
builder.Services.AddSingleton<IMailProvider, MockMailProvider>();

builder.Services.AddTransient<SearchEmailsTool>();

builder.Services.AddTransient<MailAgent>();

using var host = builder.Build();

// Resolve the agent and run it once
var agent = host.Services.GetRequiredService<MailAgent>();
await agent.RunOnceAsync();

// Exit cleanly
await host.StopAsync();
