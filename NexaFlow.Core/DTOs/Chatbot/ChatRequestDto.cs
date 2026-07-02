namespace NexaFlow.Core.DTOs.Chatbot
{
    public record ChatRequestDto(string Message, List<ChatMessageDto> History);
}
