using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NosyAgent.Core.Models;
using NosyAgent.Core.Providers;

namespace NosyAgent.Infrastructure.Providers
{
    // A simple in-memory provider used for development and tests.
    public class MockMailProvider : IMailProvider
    {
        private readonly List<Email> _store = new()
        {
            new Email { Id = "1", Sender = "news@store.example", Subject = "Huge sale this week", ReceivedAt = DateTime.UtcNow.AddDays(-40), IsRead = true, HasAttachments = false , Body = "Check our products!" },
            new Email { Id = "2", Sender = "friend@example.com", Subject = "Lunch tomorrow?", ReceivedAt = DateTime.UtcNow.AddDays(-5), IsRead = true, HasAttachments = false , Body = "Sure, what time works for you?" },
            new Email { Id = "3", Sender = "alerts@service.example", Subject = "Subscription expiring", ReceivedAt = DateTime.UtcNow.AddDays(-90), IsRead = false, HasAttachments = true , Body = "Your subscription is expiring soon." },
            new Email { Id = "4", Sender = "spam@example.com", Subject = "You won!", ReceivedAt = DateTime.UtcNow.AddDays(-365), IsRead = true, HasAttachments = false, Body = "Congratulations! You have won a prize!" },
            new Email{
                Id = "5",
                Sender = "security@paypa1-support.example",
                Subject = "Your account will be suspended",
                Body = """
               We detected unusual activity on your account.
               Your account will be suspended within 24 hours.
               Verify your identity immediately using the link below.
               """,
            ReceivedAt = DateTime.UtcNow.AddDays(-240),
            IsRead = true,
            HasAttachments = false
            },
            new Email
{
    Id = "8",
    Sender = "billing@service.example",
    Subject = "Payment failed",
    Body = """
           Your recent payment could not be processed.
           Please review your billing information.
           """,
    ReceivedAt = DateTime.UtcNow.AddDays(-300),
    IsRead = true,
    HasAttachments = false
},
        };

        public async Task<IReadOnlyList<Email>> SearchAsync(EmailSearchCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<Email> q = _store;

            if (!string.IsNullOrWhiteSpace(criteria.Sender))
                q = q.Where(e => e.Sender.Contains(criteria.Sender, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(criteria.SubjectContains))
                q = q.Where(e => e.Subject.Contains(criteria.SubjectContains, StringComparison.OrdinalIgnoreCase));

            if (criteria.OlderThanDays.HasValue)
            {
                var cutoff = DateTime.UtcNow.AddDays(-criteria.OlderThanDays.Value);
                q = q.Where(e => e.ReceivedAt <= cutoff);
            }

            if (criteria.IsRead.HasValue)
                q = q.Where(e => e.IsRead == criteria.IsRead.Value);

            if (criteria.HasAttachments.HasValue)
                q = q.Where(e => e.HasAttachments == criteria.HasAttachments.Value);

            return q.ToArray();
        }

        public Task<Email?> GetAsync(string id)
        {
            var e = _store.Find(x => x.Id == id);
            return Task.FromResult<Email?>(e);
        }

        public Task MoveToBinAsync(string id)
        {
            // In the mock provider we simply remove the item to simulate moving to bin.
            _store.RemoveAll(e => e.Id == id);
            return Task.CompletedTask;
        }
    }
}
