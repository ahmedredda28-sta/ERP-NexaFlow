using System.Threading;
using System.Threading.Tasks;

namespace NexaFlow.Core.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
    }
}
