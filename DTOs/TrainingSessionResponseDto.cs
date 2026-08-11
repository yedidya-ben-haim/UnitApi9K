namespace UnitApi9K.DTOs;

public class TrainingSessionResponseDto
{
    public int Id { get; set; }
    public DateTime SessionDate { get; set; }
    public int DurationMinutes { get; set; }
    public string TrainingType { get; set; } = string.Empty;
    public int PerformanceScore { get; set; }
    public bool Passed { get; set; }
    public string Evaluator { get; set; } = string.Empty;
}