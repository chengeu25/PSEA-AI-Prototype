using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Data;
using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public class StoryArcService : IStoryArcService
{
    private readonly AppDbContext _db;

    public StoryArcService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<StoryArc>> GetAllAsync() =>
        await _db.StoryArcs.ToListAsync();

    public async Task<StoryArc?> GetByIdAsync(int id) =>
        await _db.StoryArcs.FindAsync(id);

    public async Task<StoryArc> CreateAsync(StoryArc storyArc)
    {
        _db.StoryArcs.Add(storyArc);
        await _db.SaveChangesAsync();
        return storyArc;
    }

    public async Task<DeleteOutcome> DeleteAsync(int id)
    {
        var storyArc = await _db.StoryArcs.FindAsync(id);

        if (storyArc is null)
            return DeleteOutcome.NotFound;

        _db.StoryArcs.Remove(storyArc);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // An episode still references this story arc; the FK is Restrict, not Cascade.
            return DeleteOutcome.Conflict;
        }

        return DeleteOutcome.Deleted;
    }
}
