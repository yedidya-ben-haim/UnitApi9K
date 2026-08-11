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
    public async Task<ActionResult<int>> CreateDogAsync(CreateDogDto dog)
    {
        return Ok(await _service.CreateDogAsync(dog));
    }
    
    
}