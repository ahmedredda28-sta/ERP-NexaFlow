using NexaFlow.Core.DTOs.Chatbot;

namespace NexaFlow.Core.Interfaces
{
    public interface IChatbotService
    {
        Task<ChatResponseDto> ChatAsync(ChatRequestDto request, CancellationToken ct = default);
    }
}
