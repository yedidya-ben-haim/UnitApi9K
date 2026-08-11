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

    public async Task<DogResponseDto> CreateDogAsync(CreateDogDto dog)
    {
        
        dog.Status ??= "InTraining";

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
        await _context.SaveChangesAsync();
        
        return new DogResponseDto
        {
            Id = newDog.Id,
            Name = newDog.Name,
            Breed = newDog.Breed,
            MicrochipId = newDog.MicrochipId,
            DateOfBirth = newDog.DateOfBirth,
            Specialty = newDog.Specialty,
            Status = newDog.Status
        };
    }

    public async Task<bool> ExistsMicrochipIdAsync(string microchipId)
    {
        return await _context.Dogs.AnyAsync(d => d.MicrochipId == microchipId);
    }

    public async Task<IEnumerable<DogFilteredDto>> SearchDogAsync(string? specialty, string? status)
    {
        var query = _context.Dogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(specialty))
        {
                query = query.Where(d => d.Specialty == specialty);
        }
        if (!string.IsNullOrWhiteSpace(status))
        {
                query = query.Where(d => d.Status == status);
        }

        return await query.Select(d => new DogFilteredDto
        {
            Id = d.Id,
            Name = d.Name,
            Breed = d.Breed,
            Specialty = d.Specialty,
            Status = d.Status
        }).ToListAsync();
    }
     
}