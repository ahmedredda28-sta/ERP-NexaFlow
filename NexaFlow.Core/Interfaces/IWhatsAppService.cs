using System.Threading;
using System.Threading.Tasks;

namespace NexaFlow.Core.Interfaces
{
    public interface IWhatsAppService
    {
        Task SendMessageAsync(string to, string message, CancellationToken ct = default);
    }
}
