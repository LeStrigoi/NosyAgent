namespace NosyAgent.Core.LLM;

public sealed record LanguageModelResponse(
    LanguageModelResponseType Type,
    string? Text = null,
    string? ToolName = null,
    string? ToolArguments = null,
    string? ToolCallId = null);
