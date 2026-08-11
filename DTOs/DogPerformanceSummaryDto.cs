namespace UnitApi9K.DTOs;

public class DogPerformanceSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? TrainingCount { get; set; }
    public decimal AvgPerformanceScore { get; set; }
}