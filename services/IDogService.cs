using UnitApi9K.DTOs;

namespace UnitApi9K.services;

public interface IDogService
{
    Task<DogDetailsDto?> GetDogById(int id);
}