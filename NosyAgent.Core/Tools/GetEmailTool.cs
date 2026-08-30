using NosyAgent.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NosyAgent.Core.Tools
{
    public class GetEmailTool : ITool
    {
        private readonly IMailProvider _mailProvider;
        public bool RequiresApproval => false;

        public GetEmailTool(IMailProvider mailProvider)
        {
            _mailProvider = mailProvider;
        }
        ToolDefinition ITool.Definition => new(
            "get_email",
            "Get the details of a specific email by its ID.",
            """
            {
              "type": "object",
              "properties": {
                "id": {
                  "type": "string",
                  "description": "The ID of the email to retrieve."
                }
              },
              "required": ["id"]
                                        }
            """);


        public async Task<string> ExecuteAsync(
            string arguments,
            CancellationToken cancellationToken = default)
        {
            var request = JsonSerializer.Deserialize<GetEmailArguments>(
                arguments,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (request is null || string.IsNullOrWhiteSpace(request.Id))
            {
                throw new InvalidOperationException(
                    "Invalid arguments for get_email.");
            }

            var email = await _mailProvider.GetAsync(request.Id);

            if (email is null)
            {
                return JsonSerializer.Serialize(new
                {
                    found = false,
                    id = request.Id
                });
            }

            return JsonSerializer.Serialize(new
            {
                found = true,
                email
            });
        }

        private sealed record GetEmailArguments(string Id);
    }
}
