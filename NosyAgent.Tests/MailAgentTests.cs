using System.Threading.Tasks;
using Xunit;
using NosyAgent.Core.Models;
using NosyAgent.Infrastructure.Providers;
using NosyAgent.Core.Providers;

namespace NosyAgent.Tests
{
    public class MailAgentTests
    {
        [Fact]
        public async Task SuggestCleanupAsync_ReturnsOldMessages()
        {
            // Arrange
            var provider = new MockMailProvider();
            var criteria = new EmailSearchCriteria(); // use defaults -> older than 30 days

            // Act
            var suggestions = await provider.SearchAsync(criteria);

            // Assert: mock provider has at least one message older than 30 days (ids 1,3,4)
            Assert.NotEmpty(suggestions);
            Assert.Contains(suggestions, e => e.Id == "1" || e.Id == "3" || e.Id == "4");
        }
    }
}
