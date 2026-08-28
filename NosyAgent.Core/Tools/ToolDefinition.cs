namespace NosyAgent.Core.Tools;

public sealed record ToolDefinition(
    string Name,
    string Description,
    string ParametersSchema);
