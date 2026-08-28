#pragma warning disable OPENAI001 // using evaluation-only OpenAI.Responses.ResponsesClient

using System.Diagnostics.CodeAnalysis;
using NosyAgent.Core.LLM;
using OpenAI.Responses;

[assembly: SuppressMessage("Usage", "OPENAI001", Justification = "Temporary use of evaluation ResponsesClient; plan to migrate to stable API")]

namespace NosyAgent.Infrastructure.LLM
{
    public sealed class OpenAILanguageModel : ILanguageModel
    {
        private readonly ResponsesClient _client;
        private readonly string _model;

        public OpenAILanguageModel(string apiKey, string model)
        {
            _client = new ResponsesClient(apiKey);
            _model = model;
        }
        public async Task<LanguageModelResponse> GetResponseAsync(LanguageModelRequest request, CancellationToken cancellationToken = default)
        {
            var systemMessage = request.Messages
            .FirstOrDefault(m => m.Role == ChatMessageRole.System);

            var options = new CreateResponseOptions
            {
                Model = _model,
                Instructions = systemMessage?.Content
            };

            foreach (var message in request.Messages)
            {
                switch (message.Role)
                {
                    case ChatMessageRole.User:
                        options.InputItems.Add(
                        ResponseItem.CreateUserMessageItem(message.Content));
                        break;
                    case ChatMessageRole.Assistant:
                        options.InputItems.Add(
                ResponseItem.CreateFunctionCallItem(
                    message.ToolCallId!,
                    message.ToolName!,
                    BinaryData.FromString(message.Content)));
                        break;

                    case ChatMessageRole.Tool:
                        options.InputItems.Add(
                ResponseItem.CreateFunctionCallOutputItem(
                    message.ToolCallId!,
                    message.Content));

                        break;
                }
            }

            foreach (var tool in request.Tools)
            {
                var parameters = BinaryData.FromString(tool.ParametersSchema);
                options.Tools.Add(
                    ResponseTool.CreateFunctionTool(
                        functionName: tool.Name,
                        functionDescription: tool.Description,
                        functionParameters: parameters,
                        strictModeEnabled: false));
            }

            var response = await _client.CreateResponseAsync(
                options,
                cancellationToken);

            foreach (var outputItem in response.Value.OutputItems)
            {
                if (outputItem is FunctionCallResponseItem functionCall)
                {
                    return new LanguageModelResponse(
                       LanguageModelResponseType.ToolCall,
                       ToolName: functionCall.FunctionName,
                       ToolArguments: functionCall.FunctionArguments.ToString(),
                       ToolCallId: functionCall.CallId);
                }
            }

            return new LanguageModelResponse(
                LanguageModelResponseType.Text,
                Text: response.Value.GetOutputText());

        }
    }
}


#pragma warning restore OPENAI001
