using NosyAgent.Core.Models;
using NosyAgent.Core.Providers;

namespace NosyAgent.Core.Tools
{
    public class SearchEmailsTool
    {
        private readonly IMailProvider _mailProvider;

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
