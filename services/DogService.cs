using Microsoft.EntityFrameworkCore;
using UnitApi9K.Data;
using UnitApi9K.DTOs;

namespace UnitApi9K.services;

public class DogService: IDogService
{
    private readonly Unit9KDbContext _context;

    public DogService(Unit9KDbContext context)
    {
        _context = context;
    }

    public async Task<DogDetailsDto?> GetDogById(int id)
    {
        return await _context.Dogs.Where(d => d.Id == id)
            .Select(d => new DogDetailsDto
            {
                Id = d.Id,
                Name = d.Name,
                Breed = d.Breed,
                MicrochipId = d.MicrochipId,
                DateOfBirth = d.DateOfBirth,
                Specialty = d.Specialty,
                Status = d.Status
            }).FirstOrDefaultAsync();
    }
}