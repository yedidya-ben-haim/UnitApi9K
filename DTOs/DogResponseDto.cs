using System.ComponentModel.DataAnnotations;
using UnitApi9K.Models;

namespace UnitApi9K.DTOs;

public class DogResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public string MicrochipId { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Specialty { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}