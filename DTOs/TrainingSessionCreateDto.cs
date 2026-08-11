using System.ComponentModel.DataAnnotations;

namespace UnitApi9K.DTOs;

public class TrainingSessionCreateDto
{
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
    
    [Required]
    [StringLength(100)]
    public string Evaluator { get; set; } = string.Empty;
    
    [Required]
    public int dogId { get; set; }

}