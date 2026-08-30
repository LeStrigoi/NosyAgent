namespace NosyAgent.Core.Approval;

public interface IApprovalService
{
    Task<bool> RequestApprovalAsync(
        string toolName,
        string arguments,
        CancellationToken cancellationToken = default);
}