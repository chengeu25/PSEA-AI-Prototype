using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Data;
using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public class SeasonService : ISeasonService
{
    private readonly AppDbContext _db;

    public SeasonService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Season>> GetAllAsync() =>
        await _db.Seasons.ToListAsync();

    public async Task<Season?> GetByIdAsync(int id) =>
        await _db.Seasons.FindAsync(id);

    public async Task<Season> CreateAsync(Season season)
    {
        _db.Seasons.Add(season);
        await _db.SaveChangesAsync();
        return season;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var season = await _db.Seasons.FindAsync(id);

        if (season is null)
            return false;

        _db.Seasons.Remove(season);
        await _db.SaveChangesAsync();

        return true;
    }
}
