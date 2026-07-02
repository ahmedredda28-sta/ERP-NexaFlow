using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexaFlow.Core.DTOs.Chatbot;
using NexaFlow.Core.Interfaces;

namespace NexaFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ChatController : ControllerBase
    {
        private readonly IChatbotService _chatbotService;

        public ChatController(IChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] ChatRequestDto request, CancellationToken ct)
        {
            var response = await _chatbotService.ChatAsync(request, ct);
            return Ok(response);
        }
    }
}
