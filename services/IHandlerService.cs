namespace UnitApi9K.services;

public interface IHandlerService
{
    Task<bool> DeleteHandlerAsync(int handlerId);
    
}