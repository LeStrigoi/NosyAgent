using NosyAgent.Core.Models;
using NosyAgent.Core.Providers;
using System.Text.Json;

namespace NosyAgent.Core.Tools
{
    public class SearchEmailsTool : ITool
    {
        private readonly IMailProvider _mailProvider;
        public bool RequiresApproval => false;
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

        public async Task<IReadOnlyList<Email>> ExecuteAsync(
            EmailSearchCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            return await _mailProvider.SearchAsync(
                criteria,
                cancellationToken);
        }

        public async Task<string> ExecuteAsync(string arguments, CancellationToken cancellationToken = default)
        {
            var criteria = JsonSerializer.Deserialize<EmailSearchCriteria>(
                        arguments,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

            if (criteria is null)
            {
                throw new InvalidOperationException(
                    "Invalid arguments for search_emails.");
            }

            var emails = await ExecuteAsync(
                criteria,
                cancellationToken);

            return JsonSerializer.Serialize(emails);
        }
    }
}
