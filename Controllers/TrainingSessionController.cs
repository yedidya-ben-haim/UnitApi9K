using UnitApi9K.services;

namespace UnitApi9K.Controllers;

public class TrainingSessionController
{
    private readonly ITrainingSessionService _service;

    public TrainingSessionController(ITrainingSessionService service)
    {
        _service = service;
    }
}