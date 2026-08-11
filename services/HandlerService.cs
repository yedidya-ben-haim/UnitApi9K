using Microsoft.EntityFrameworkCore;
using UnitApi9K.Data;

namespace UnitApi9K.services;

public class HandlerService: IHandlerService
{
    private readonly Unit9KDbContext _context;

    public HandlerService(Unit9KDbContext context)
    {
        _context = context;
    }

    public async Task<bool> DeleteHandlerAsync(int handlerId)
    {
        var handler = await _context.Handlers
            .FirstOrDefaultAsync(h =>h.Id == handlerId);

        if (handler is null)
        {
            return false;
        }

        _context.Remove(handler);
        await _context.SaveChangesAsync();
        return true;

    }
    

}