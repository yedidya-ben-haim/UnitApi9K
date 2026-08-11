namespace UnitApi9K.DTOs;

public class DogWithHandlerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? HandlerName { get; set; }
    public string? HandlerRank { get; set; }
}