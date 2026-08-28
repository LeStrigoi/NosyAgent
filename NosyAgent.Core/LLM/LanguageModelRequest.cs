using NosyAgent.Core.Tools;

namespace NosyAgent.Core.LLM;

public sealed record LanguageModelRequest(
    IReadOnlyList<ChatMessage> Messages,
    IReadOnlyList<ToolDefinition> Tools);