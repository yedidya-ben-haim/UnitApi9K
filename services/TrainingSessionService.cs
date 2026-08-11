using Microsoft.EntityFrameworkCore;
using UnitApi9K.Data;
using UnitApi9K.DTOs;
using UnitApi9K.Models;

namespace UnitApi9K.services;

public class TrainingSessionService: ITrainingSessionService
{
    private readonly Unit9KDbContext _context;

    public TrainingSessionService(Unit9KDbContext context)
    {
        _context = context;
    }
    public async Task<TrainingSessionResponseDto?> GetTrainingSessionByIdAsync(int id)
    {
        return await _context.TrainingSessions
            .Select(t => new TrainingSessionResponseDto
            {
                Id = t.Id,
                SessionDate = t.SessionDate,
                DurationMinutes = t.DurationMinutes,
                TrainingType = t.TrainingType,
                PerformanceScore = t.PerformanceScore,
                Passed = t.Passed,
                Evaluator = t.Evaluator
            })
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<TrainingSessionDetailDto>> GetTrainingSessionDetailsAsync()
    {
        return await _context.TrainingSessions.Select(t => new TrainingSessionDetailDto
        {
            Id = t.Id,
            SessionDate = t.SessionDate,
            DurationMinutes = t.DurationMinutes,
            TrainingType = t.TrainingType,
            PerformanceScore = t.PerformanceScore,
            Passed = t.Passed,
            Evaluator = t.Evaluator,
            DogName = t.Dog.Name,
            DogSpecialty = t.Dog.Specialty,
            HandlerName = t.Dog.Handler.FullName?? "no handler"
        }).ToListAsync();
    }

    public Task<IEnumerable<TrainingSessionPagingDto>> GetTrainingSessionPagingAsync(int page, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TrainingSessionResponseDto> CreateTrainingSessionAsync(TrainingSessionCreateDto trainingSession)
    {
        var passed = trainingSession.PerformanceScore >= 75;

        var newTrainingSession = new TrainingSession
        {
            SessionDate = trainingSession.SessionDate,
            DurationMinutes = trainingSession.DurationMinutes,
            TrainingType = trainingSession.TrainingType,
            PerformanceScore = trainingSession.PerformanceScore,
            Passed = passed,
            Evaluator = trainingSession.Evaluator,
            DogId = trainingSession.dogId
        };

        _context.TrainingSessions.Add(newTrainingSession);
        await _context.SaveChangesAsync();

        return new TrainingSessionResponseDto
        {
            Id = newTrainingSession.Id,
            SessionDate = newTrainingSession.SessionDate,
            DurationMinutes = newTrainingSession.DurationMinutes,
            TrainingType = newTrainingSession.TrainingType,
            PerformanceScore = newTrainingSession.PerformanceScore,
            Passed = newTrainingSession.Passed,
            Evaluator = newTrainingSession.Evaluator
        };
    }
    
}