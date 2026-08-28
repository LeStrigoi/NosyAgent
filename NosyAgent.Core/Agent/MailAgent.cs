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
        private readonly SearchEmailsTool _searchEmailsTool;

        public MailAgent(ILanguageModel languageModel, SearchEmailsTool searchEmailsTool)
        {
            _languageModel = languageModel;
            _searchEmailsTool = searchEmailsTool;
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

            var response = await _languageModel.GetResponseAsync(
                new LanguageModelRequest(
                    messages,
                    Tools:
                    [
                        _searchEmailsTool.Definition
                    ]),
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
            }
        }

        private async Task ExecuteToolCallAsync(
            LanguageModelResponse response,
            List<ChatMessage> messages,
            CancellationToken cancellationToken)
        {
            if (response.ToolName != "search_emails")
            {
                throw new InvalidOperationException($"Unknown tool requested: {response.ToolName}");
            }

            // Add message indicating the assistant requested the execution of the search_emails tool.
            messages.Add(new ChatMessage(
                ChatMessageRole.Assistant,
                response.ToolArguments!,
                response.ToolName,
                response.ToolCallId));

            var criteria = JsonSerializer.Deserialize<EmailSearchCriteria>(
                response.ToolArguments!,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (criteria is null)
            {
                throw new InvalidOperationException(
                    "Could not deserialize tool arguments.");
            }

            // Execute the search_emails tool and get the results.
            var emails = await _searchEmailsTool.ExecuteAsync(
                criteria,
                cancellationToken);

            // Add message indicating the assistant received the results of the search_emails tool.
            messages.Add(
                new ChatMessage(
                    ChatMessageRole.Tool,
                    JsonSerializer.Serialize(emails),
                    response.ToolName,
                    response.ToolCallId));


            // Send the results back to the language model.
            var finalResponse = await _languageModel.GetResponseAsync(
                new LanguageModelRequest(
                    messages,
                    [_searchEmailsTool.Definition]),
                cancellationToken);

            if (finalResponse.Type == LanguageModelResponseType.Text)
            {
                Console.WriteLine(finalResponse.Text);
            }
        }
    }
}

