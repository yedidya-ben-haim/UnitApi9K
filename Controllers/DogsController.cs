using Microsoft.AspNetCore.Mvc;
using UnitApi9K.DTOs;
using UnitApi9K.services;

namespace UnitApi9K.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DogsController : ControllerBase
{
    private readonly IDogService _service;

    public DogsController(IDogService service)
    {
        _service = service;
    }
    
    //GET /api/dogs/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<DogDetailsDto>> GetDogById(int id)
    {
        var dog = await _service.GetDogByIdAsync(id);

        if (dog is null)
        {
            return NotFound();
        }

        return Ok(dog);
    }

    //POST /api/dogs
    [HttpPost]
    public async Task<ActionResult<DogResponseDto>> CreateDog(CreateDogDto dog)
    {
        var microchipIdExist = await _service.ExistsMicrochipIdAsync(dog.MicrochipId);

        if (microchipIdExist)
        {
            return BadRequest("MicrochipId is exist");
        }
        if (dog.DateOfBirth >= DateTime.Today)
        {
            return BadRequest("DateOfBirth must be a date in the past");
        }
        
        var dogCreated =  await _service.CreateDogAsync(dog);

        return CreatedAtAction(nameof(GetDogById), 
            new { id = dogCreated.Id }, 
            dogCreated);

    }
    
    //GET /api/dogs/search
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<DogFilteredDto>>> SearchDog(string? specialty, string? status)
    {
        var allowedSpecialty = new[]
        {
            "ExplosiveDetection", 
            "NarcoticsDetection", 
            "Tracking", 
            "Attack", 
            "Search"
        };

        var allowedStatus = new[]
        {
            "Active",
            "InTraining",
            "Retired"
        };

        if (!allowedSpecialty.Contains(specialty) && !string.IsNullOrWhiteSpace(specialty))
        {
            return BadRequest("Invalid specialty");
        }

        if (!allowedStatus.Contains(status) && !string.IsNullOrWhiteSpace(status))
        {
            return BadRequest("Invalid status");
        }
        
        return Ok(await _service.SearchDogAsync(specialty, status));
    }
    
    //GET /api/dogs/with-handler
    [HttpGet("with-handler")]
    public async Task<ActionResult<IEnumerable<DogWithHandlerDto>>> GetDogsWithHandlerAsync()
    {
        return Ok(await _service.GetDogsWithHandlerAsync());
    }
}