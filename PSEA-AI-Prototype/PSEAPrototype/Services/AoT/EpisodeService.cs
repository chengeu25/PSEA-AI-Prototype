using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Data;
using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public class EpisodeService : IEpisodeService
{
    private readonly AppDbContext _db;

    public EpisodeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Episode>> GetAllAsync() =>
        await _db.Episodes.ToListAsync();

    public async Task<Episode?> GetByIdAsync(int id) =>
        await _db.Episodes.FindAsync(id);

    public async Task<Episode> CreateAsync(Episode episode)
    {
        _db.Episodes.Add(episode);
        await _db.SaveChangesAsync();
        return episode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var episode = await _db.Episodes.FindAsync(id);

        if (episode is null)
            return false;

        _db.Episodes.Remove(episode);
        await _db.SaveChangesAsync();

        return true;
    }
}
