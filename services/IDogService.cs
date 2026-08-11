using UnitApi9K.DTOs;

namespace UnitApi9K.services;

public interface IDogService
{
    Task<DogDetailsDto?> GetDogByIdAsync(int id);

    Task<int> CreateDogAsync(CreateDogDto dog);
}