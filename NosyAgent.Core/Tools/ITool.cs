namespace NosyAgent.Core.Tools;

public interface ITool
{
    ToolDefinition Definition { get; }

    Task<string> ExecuteAsync(
        string arguments,
        CancellationToken cancellationToken = default);
}