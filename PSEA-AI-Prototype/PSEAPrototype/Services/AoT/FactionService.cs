using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Data;
using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public class FactionService : IFactionService
{
    private readonly AppDbContext _db;

    public FactionService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Faction>> GetAllAsync() =>
        await _db.Factions.ToListAsync();

    public async Task<Faction?> GetByIdAsync(int id) =>
        await _db.Factions.FindAsync(id);

    public async Task<Faction> CreateAsync(Faction faction)
    {
        _db.Factions.Add(faction);
        await _db.SaveChangesAsync();
        return faction;
    }

    public async Task<DeleteOutcome> DeleteAsync(int id)
    {
        var faction = await _db.Factions.FindAsync(id);

        if (faction is null)
            return DeleteOutcome.NotFound;

        _db.Factions.Remove(faction);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // A character still references this faction; the FK is Restrict, not Cascade.
            return DeleteOutcome.Conflict;
        }

        return DeleteOutcome.Deleted;
    }
}
