using System.ComponentModel.DataAnnotations;

namespace UnitApi9K.Models;

public class Handler
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    public string PersonalNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Rank { get; set; } = string.Empty;

    [Required]
    [Range(0,40)]
    public int YearsOfExperience { get; set; }

    [Required]
    [StringLength(100)]
    public string BaseAssigned { get; set; } = string.Empty;
    
    public Dog? Dog { get; set; }
}