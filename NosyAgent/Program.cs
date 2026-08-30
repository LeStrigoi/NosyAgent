using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NosyAgent.Core.Agent;
using NosyAgent.Core.Approval;
using NosyAgent.Core.LLM;
using NosyAgent.Core.Providers;
using NosyAgent.Core.Tools;
using NosyAgent.Infrastructure.Approval;
using NosyAgent.Infrastructure.LLM;
using NosyAgent.Infrastructure.Providers;

// Compose and run a single execution of MailAgent.
var builder = Host.CreateApplicationBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Configuration
var apiKey = builder.Configuration["OpenAI:ApiKey"]
    ?? throw new InvalidOperationException(
        "OpenAI API key is not configured.");

// Infrastructrure
builder.Services.AddSingleton<IMailProvider, MockMailProvider>(); 

builder.Services.AddSingleton<ILanguageModel>(_ =>
    new OpenAILanguageModel(
        apiKey,
        "gpt-5.2"));


// Tools
builder.Services.AddTransient<ITool, SearchEmailsTool>();
builder.Services.AddTransient<ITool, GetEmailTool>();
builder.Services.AddTransient<ITool, MoveToBinTool>();
builder.Services.AddSingleton<ToolRegistry>();

// Agent
builder.Services.AddSingleton(
    new MailAgentOptions
    {
        MaxIterations = 10
    });
builder.Services.AddTransient<IApprovalService, ConsoleApprovalService>();
builder.Services.AddTransient<MailAgent>();

using var host = builder.Build();

// Resolve the agent and run it once
var agent = host.Services.GetRequiredService<MailAgent>();
await agent.RunOnceAsync(
    """
    Find suspicious emails older than 6 months.
    Inspect them carefully.
    If an email is clearly suspicious, move it to the bin.
    """
    );

// Exit cleanly
await host.StopAsync();
