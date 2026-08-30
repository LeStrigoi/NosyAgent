using NosyAgent.Core.Approval;

namespace NosyAgent.Infrastructure.Approval;

public sealed class ConsoleApprovalService : IApprovalService
{
    public Task<bool> RequestApprovalAsync(
        string toolName,
        string arguments,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine();
        Console.WriteLine("The agent wants to perform an action:");
        Console.WriteLine($"Tool: {toolName}");
        Console.WriteLine($"Arguments: {arguments}");
        Console.Write("Approve? (y/n): ");

        var answer = Console.ReadLine();

        var approved = string.Equals(
            answer,
            "y",
            StringComparison.OrdinalIgnoreCase);

        return Task.FromResult(approved);
    }
}