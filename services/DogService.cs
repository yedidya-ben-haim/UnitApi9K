using Microsoft.EntityFrameworkCore;
using UnitApi9K.Data;
using UnitApi9K.DTOs;
using UnitApi9K.Models;

namespace UnitApi9K.services;

public class DogService: IDogService
{
    private readonly Unit9KDbContext _context;

    public DogService(Unit9KDbContext context)
    {
        _context = context;
    }

    public async Task<DogDetailsDto?> GetDogByIdAsync(int id)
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

    public async Task<int> CreateDogAsync(CreateDogDto dog)
    {
        
        if (dog.Status is null)
        {
            dog.Status = "InTraining";
        }

        var newDog = new Dog
        {
            Name = dog.Name,
            Breed = dog.Breed,
            MicrochipId = dog.MicrochipId,
            DateOfBirth = dog.DateOfBirth,
            Specialty = dog.Specialty,
            Status = dog.Status
        };

        _context.Dogs.Add(newDog);
        var update = await _context.SaveChangesAsync();

        return update;

    }
}