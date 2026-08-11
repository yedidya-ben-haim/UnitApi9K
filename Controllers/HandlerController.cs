using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnitApi9K.services;

namespace UnitApi9K.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HandlerController: ControllerBase
{
    private readonly IHandlerService _service;

    public HandlerController(IHandlerService service)
    {
        _service = service;
    }
    
    //DELETE /api/handlers/{handlerId}
    [HttpDelete("{handlerId}")]
    public async Task<IActionResult> DeleteHandler(int handlerId)
    {
        var deleted = await _service.DeleteHandlerAsync(handlerId);

        if (!deleted)
        {
            return NotFound("the handler not found");
        }
        return NoContent();
    }
}