
using Microsoft.AspNetCore.Mvc;

namespace AiChatWidgetDemo.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    [HttpPost]
    public IActionResult Post([FromBody] ChatRequest request)
    {
        // Placeholder AI response logic
        var response = new ChatResponse
        {
            Message = $"AI says: I received '{request.Message}'"
        };

        return Ok(response);
    }
}

public record ChatRequest(string Message);
public record ChatResponse(string Message);
