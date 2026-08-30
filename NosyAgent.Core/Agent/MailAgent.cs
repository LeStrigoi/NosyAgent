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

        public MailAgent(ILanguageModel languageModel, ToolRegistry toolRegistry)
        {
            _languageModel = languageModel;
            _toolRegistry = toolRegistry;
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

            while (true)
            {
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
                    await ExecuteToolCallAsync(
                        response,
                        messages,
                        cancellationToken);

                    continue;
                }

                throw new InvalidOperationException(
                    $"Unsupported language model response type: {response.Type}");
            }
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
                Console.WriteLine();
                Console.WriteLine("The agent wants to perform an action:");
                Console.WriteLine($"Tool: {response.ToolName}");
                Console.WriteLine($"Arguments: {response.ToolArguments}");
                Console.Write("Approve? (y/n): ");

                var approval = Console.ReadLine();

                // If the user does not approve, record the rejection and return.
                if (!string.Equals(approval, "y", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Action rejected by user.");

                    messages.Add(
                        new ChatMessage(
                            ChatMessageRole.Tool,
                            "The user rejected this action.",
                            response.ToolName,
                            response.ToolCallId));

                    return;
                }
            }

            // Execute the search_emails tool and get the results.
            var toolResult = await tool.ExecuteAsync(
                response.ToolArguments!,
                cancellationToken);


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

