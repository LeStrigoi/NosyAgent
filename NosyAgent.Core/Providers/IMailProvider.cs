using System.Collections.Generic;
using System.Threading.Tasks;
using NosyAgent.Core.Models;

namespace NosyAgent.Core.Providers
{
    public interface IMailProvider
    {
        Task<IReadOnlyList<Email>> SearchAsync(EmailSearchCriteria criteria,
            CancellationToken cancellationToken = default);
        Task<Email?> GetAsync(string id);
        Task MoveToBinAsync(string id);
    }
}
