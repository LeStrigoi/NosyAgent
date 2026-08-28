using NosyAgent.Core.Models;
using NosyAgent.Core.Providers;

namespace NosyAgent.Core.Tools
{
    public class SearchEmailsTool
    {
        private readonly IMailProvider _mailProvider;
        public ToolDefinition Definition =>
    new(
        Name: "search_emails",
        Description: """
            Search the user's emails using filters such as sender,
            subject, age, read status and attachments.
            Use this tool when you need to find emails matching
            specific criteria.
            """,
        ParametersSchema: """
            {
              "type": "object",
              "properties": {
                "sender": {
                  "type": "string"
                },
                "subjectContains": {
                  "type": "string"
                },
                "olderThanDays": {
                  "type": "integer"
                },
                "isRead": {
                  "type": "boolean"
                },
                "hasAttachments": {
                  "type": "boolean"
                }
              }
            }
            """);


        public SearchEmailsTool(IMailProvider mailProvider)
        {
            _mailProvider = mailProvider;
        }

        public Task<IReadOnlyList<Email>> ExecuteAsync(
            EmailSearchCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            return _mailProvider.SearchAsync(
                criteria,
                cancellationToken);
        }
    }
}
