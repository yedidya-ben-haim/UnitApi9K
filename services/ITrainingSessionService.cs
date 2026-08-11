using UnitApi9K.DTOs;
using UnitApi9K.Models;

namespace UnitApi9K.services;

public interface ITrainingSessionService
{
    Task<TrainingSessionResponseDto> CreateTrainingSessionAsync(TrainingSessionCreateDto trainingSession);
    Task<TrainingSessionResponseDto?> GetTrainingSessionByIdAsync(int id);
    Task<IEnumerable<TrainingSessionDetailDto>> GetTrainingSessionDetailsAsync();
    Task<IEnumerable<TrainingSessionPagingDto>> GetTrainingSessionPagingAsync(int page, int pageSize);
}