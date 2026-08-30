namespace NosyAgent.Core.Tools;

public interface ITool
{
    ToolDefinition Definition { get; }
    bool RequiresApproval { get; }

    Task<string> ExecuteAsync(
        string arguments,
        CancellationToken cancellationToken = default);
}