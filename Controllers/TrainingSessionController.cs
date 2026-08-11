using Microsoft.AspNetCore.Mvc;
using UnitApi9K.DTOs;
using UnitApi9K.services;

namespace UnitApi9K.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingSessionController: ControllerBase
{
    private readonly ITrainingSessionService _service;
    private readonly IDogService _dogService;

    public TrainingSessionController(ITrainingSessionService service, IDogService dogService)
    {
        _service = service;
        _dogService = dogService;
    }
    
    //GET /api/training-session/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<TrainingSessionResponseDto>> GetTrainingSessionById(int id)
    {
        var trainingSession = await _service.GetTrainingSessionByIdAsync(id);

        if (trainingSession is null)
        {
            return NotFound();
        }

        return Ok(trainingSession);
    }
    
    //POST /api/training-sessions
    [HttpPost]
    public async Task<ActionResult<TrainingSessionResponseDto>> CreateTrainingSessionAsync(TrainingSessionCreateDto trainingSession)
    {
        var dog = await _dogService.GetDogByIdAsync(trainingSession.dogId);
        if (dog is null)
        {
            return NotFound("dog not found");
        }

        if (dog.Status == "Retired")
        {
            return BadRequest("the dog status is Retired");
        }

        if (trainingSession.SessionDate > DateTime.Today)
        {
            return BadRequest("SessionDate cannot be a future date");
        }

        var newTrainingSession = await _service.CreateTrainingSessionAsync(trainingSession);

        return CreatedAtAction(nameof(GetTrainingSessionById),
            new { id = newTrainingSession.Id },
            newTrainingSession);

    }
    
    //GET /api/training-sessions/detailed
    [HttpGet("detailed")]
    public async Task<ActionResult<IEnumerable<TrainingSessionDetailDto>>> GetTrainingSessionDetailsAsync()
    {
        return Ok(await _service.GetTrainingSessionDetailsAsync());
    }
    
    //GET /api/training-sessions/paged
    
}