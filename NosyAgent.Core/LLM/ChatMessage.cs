namespace NosyAgent.Core.LLM
{
    public sealed record ChatMessage(
        ChatMessageRole Role,
        string Content,
        string? ToolName = null,
        string? ToolCallId = null);
}
