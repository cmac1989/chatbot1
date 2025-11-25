using chatbot.shared.Models;
using chatbot1.Services;
using Microsoft.AspNetCore.Mvc;

namespace chatbot1.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ChatController : Controller
{
    private readonly ChatService _chatService;

    public ChatController(ChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> Post([FromBody] ChatRequest request)
    {
        var reply = await _chatService.AskAsync(request.Message);
        return Ok(new ChatResponse { Reply = reply });
    }
    
    
}