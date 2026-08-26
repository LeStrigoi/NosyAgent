using NosyAgent.Core.Models;
using NosyAgent.Core.Providers;
using NosyAgent.Core.Tools;
using System.Threading.Tasks;

namespace NosyAgent.Core.Agent
{
    // Minimal MailAgent used by the application host to run a single pass.
    // Keeps business logic inside Core and exposes a single async entry point.
    public class MailAgent
    {
        private readonly SearchEmailsTool _searchEmailsTool;

        public MailAgent(SearchEmailsTool searchEmailsTool)
        {
            _searchEmailsTool = searchEmailsTool;
        }

        // Execute a single run of the agent. This method keeps behavior minimal:
        // it searches for messages older than 30 days using the provider.
        public async Task RunOnceAsync(CancellationToken cancellationToken = default)
        {
            var criteria = new EmailSearchCriteria { OlderThanDays = 30, IsRead = true };
            var emails = await _searchEmailsTool.ExecuteAsync(criteria, cancellationToken);
            // Intentionally minimal: the host may inspect results or the agent can
            // be extended later with more behavior. Do not perform I/O here.

            Console.WriteLine($"Found {emails.Count} emails.");

            foreach (var email in emails)
            {
                Console.WriteLine(
                    $"{email.Sender} | {email.Subject} | {email.ReceivedAt:d}");
            }
        }
    }
}
