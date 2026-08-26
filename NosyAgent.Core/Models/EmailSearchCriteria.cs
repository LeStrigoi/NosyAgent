namespace NosyAgent.Core.Models
{
    public class EmailSearchCriteria
    {
        public string? Sender { get; set; }
        public string? SubjectContains { get; set; }
        public int? OlderThanDays { get; set; }
        public bool? IsRead { get; set; }
        public bool? HasAttachments { get; set; }
    }
}
