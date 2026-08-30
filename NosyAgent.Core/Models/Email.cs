using System;

namespace NosyAgent.Core.Models
{
    public class Email
    {
        public string Id { get; init; } = string.Empty;
        public string Sender { get; init; } = string.Empty;
        public string Subject { get; init; } = string.Empty;
        public DateTime ReceivedAt { get; init; }
        public bool IsRead { get; init; }
        public bool HasAttachments { get; init; }
        public string? Body { get; set; }
    }
}
