using System.Threading;
using System.Threading.Tasks;

namespace NexaFlow.Core.Interfaces
{
    public interface ISlackService
    {
        Task SendAsync(string message, string? channel, CancellationToken ct = default);
    }
}
