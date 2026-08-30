using System.Text.Json;
using NosyAgent.Core.Providers;

namespace NosyAgent.Core.Tools;

public sealed class MoveToBinTool : ITool
{
    private readonly IMailProvider _mailProvider;

    public MoveToBinTool(IMailProvider mailProvider)
    {
        _mailProvider = mailProvider;
    }

    public bool RequiresApproval => true;

    public ToolDefinition Definition =>
        new(
            "move_to_bin",
            "Move an email to the trash/bin.",
            """
            {
              "type": "object",
              "properties": {
                "id": {
                  "type": "string",
                  "description": "The ID of the email to move to the bin."
                }
              },
              "required": ["id"]
            }
            """);

    public async Task<string> ExecuteAsync(
        string arguments,
        CancellationToken cancellationToken = default)
    {
        var request = JsonSerializer.Deserialize<MoveToBinArguments>(
            arguments,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (request is null || string.IsNullOrWhiteSpace(request.Id))
        {
            throw new InvalidOperationException(
                "Invalid arguments for move_to_bin.");
        }

        await _mailProvider.MoveToBinAsync(request.Id);

        return JsonSerializer.Serialize(new
        {
            success = true,
            id = request.Id,
            action = "moved_to_bin"
        });
    }

    private sealed record MoveToBinArguments(string Id);
}