namespace NosyAgent.Core.Tools;

public sealed class ToolRegistry
{
    private readonly Dictionary<string, ITool> _tools;

    public ToolRegistry(IEnumerable<ITool> tools)
    {
        _tools = tools.ToDictionary(
            tool => tool.Definition.Name,
            StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<ToolDefinition> Definitions =>
        _tools.Values
            .Select(tool => tool.Definition)
            .ToList();

    public ITool Get(string name)
    {
        if (_tools.TryGetValue(name, out var tool))
        {
            return tool;
        }

        throw new InvalidOperationException(
            $"Unknown tool: {name}");
    }
}