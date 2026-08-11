using System.ComponentModel.DataAnnotations;

namespace UnitApi9K.Models;

public class TrainingSession
{
    public int Id { get; set; }
    
    [Required]
    public DateTime SessionDate { get; set; }
    
    [Required]
    [Range(1, 300)]
    public int DurationMinutes { get; set; }
    
    [Required]
    [AllowedValues("Obedience", "ScentDetection", "Agility", "FieldExercise", "Endurance")]
    public string TrainingType { get; set; } = string.Empty;
    
    [Required]
    [Range(0,100)]
    public int PerformanceScore { get; set; }
    
    public bool Passed { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Evaluator { get; set; } = string.Empty;
    
    public int? DogId { get; set; }

    public Dog? Dog { get; set; } = null!;
}