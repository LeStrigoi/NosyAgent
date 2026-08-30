using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using NosyAgent.Core.Approval;
using NosyAgent.Core.LLM;
using NosyAgent.Core.Models;
using NosyAgent.Core.Providers;
using NosyAgent.Core.Tools;
using System.Text.Json;
using System.Threading.Tasks;

namespace NosyAgent.Core.Agent
{
    // Minimal MailAgent used by the application host to run a single pass.
    // Keeps business logic inside Core and exposes a single async entry point.
    public class MailAgent
    {
        private readonly ILanguageModel _languageModel;
        private readonly ToolRegistry _toolRegistry;
        private readonly IApprovalService _approvalService;
        private readonly MailAgentOptions _options;
        private readonly ILogger<MailAgent> _logger;

        public MailAgent(ILanguageModel languageModel, ToolRegistry toolRegistry, IApprovalService approvalService, MailAgentOptions options, ILogger<MailAgent> logger)
        {
            _languageModel = languageModel;
            _toolRegistry = toolRegistry;
            _approvalService = approvalService;
            _options = options;
            _logger = logger;
        }

        // Execute a single run of the agent. This method keeps behavior minimal:
        // it searches for messages older than 30 days using the provider.
        public async Task RunOnceAsync(string userRequest, CancellationToken cancellationToken = default)
        {
            var messages = new List<ChatMessage>
        {
            new(
                ChatMessageRole.System,
                """
                You are an email management assistant.

                Your job is to help the user understand and manage
                their emails.

                Use the available tools when you need information
                from the user's mailbox.
                """),

            new(
                ChatMessageRole.User,
                userRequest)
        };

            _logger.LogInformation(
                "Starting agent run for request: {UserRequest}",
                userRequest);

            for (int i = 0; i < _options.MaxIterations; i++)
            {
                _logger.LogInformation(
                "Agent iteration {Iteration}",
                i);
                var response = await _languageModel.GetResponseAsync(
                    new LanguageModelRequest(
                        messages,
                        _toolRegistry.Definitions),
                    cancellationToken);

                if (response.Type == LanguageModelResponseType.Text)
                {
                    Console.WriteLine(response.Text);
                    return;
                }

                if (response.Type == LanguageModelResponseType.ToolCall)
                {
                    _logger.LogInformation(
                        "Agent requested tool {ToolName}",
                        response.ToolName);
                    await ExecuteToolCallAsync(
                        response,
                        messages,
                        cancellationToken);

                    _logger.LogInformation(
                        "Tool {ToolName} completed",
                        response.ToolName);

                    continue;
                }
            }

            _logger.LogWarning(
                "Agent exceeded maximum number of iterations: {MaxIterations}",
                _options.MaxIterations);

            throw new InvalidOperationException(
                $"Agent exceeded the maximum number of iterations " +
                $"({_options.MaxIterations}).");
        }

        private async Task ExecuteToolCallAsync(
            LanguageModelResponse response,
            List<ChatMessage> messages,
            CancellationToken cancellationToken)
        {
            if (response.ToolName is null)
            {
                throw new InvalidOperationException(
                    "Tool call response is missing a tool name.");
            }

            if (response.ToolArguments is null)
            {
                throw new InvalidOperationException(
                    "Tool call response is missing tool arguments.");
            }

            if (response.ToolCallId is null)
            {
                throw new InvalidOperationException(
                    "Tool call response is missing a tool call ID.");
            }

            var tool = _toolRegistry.Get(response.ToolName);

            // Record the assistant's tool call.
            messages.Add(new ChatMessage(
                ChatMessageRole.Assistant,
                response.ToolArguments!,
                response.ToolName,
                response.ToolCallId));

            // If the tool requires approval, prompt the user for confirmation.
            if (tool.RequiresApproval)
            {
                var approved = await _approvalService.RequestApprovalAsync(
                    response.ToolName,
                    response.ToolArguments,
                    cancellationToken);
                if (!approved)
                {
                    _logger.LogInformation("Action rejected by user.");

                    messages.Add(
                            new ChatMessage(
                                ChatMessageRole.Tool,
                                "The user rejected this action.",
                                response.ToolName,
                                response.ToolCallId));

                    return;
                }

            }

            string toolResult;
            // Execute the search_emails tool and get the results.
            try
            {
                toolResult = await tool.ExecuteAsync(
                    response.ToolArguments,
                    cancellationToken);

                _logger.LogInformation(
                    "Tool {ToolName} completed successfully.",
                    response.ToolName);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(
                    "Tool {ToolName} execution was cancelled.",
                    response.ToolName);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Tool {ToolName} failed.",
                    response.ToolName);

                toolResult = JsonSerializer.Serialize(new
                {
                    success = false,
                    error = ex.Message
                });
            }

            // Record the tool result.
            messages.Add(
                new ChatMessage(
                    ChatMessageRole.Tool,
                    toolResult,
                    response.ToolName,
                    response.ToolCallId));
        }
    }
}

