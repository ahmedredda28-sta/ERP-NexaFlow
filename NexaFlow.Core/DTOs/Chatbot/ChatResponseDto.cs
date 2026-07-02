namespace NexaFlow.Core.DTOs.Chatbot
{
    public record ChatResponseDto(string Message, DateTime Timestamp, bool Success, string? ErrorMessage);
}
