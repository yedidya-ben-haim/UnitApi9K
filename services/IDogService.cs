using UnitApi9K.DTOs;

namespace UnitApi9K.services;

public interface IDogService
{
    Task<DogDetailsDto?> GetDogByIdAsync(int id);
    Task<DogResponseDto> CreateDogAsync(CreateDogDto dog);
    Task<bool> ExistsMicrochipIdAsync(string microchipId);
    Task<IEnumerable<DogFilteredDto>> SearchDogAsync(string? specialty, string? status);
    Task<IEnumerable<DogWithHandlerDto>> GetDogsWithHandlerAsync();

}