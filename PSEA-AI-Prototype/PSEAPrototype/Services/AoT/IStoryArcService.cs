using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public interface IStoryArcService
{
    Task<IEnumerable<StoryArc>> GetAllAsync();
    Task<StoryArc?> GetByIdAsync(int id);
    Task<StoryArc> CreateAsync(StoryArc storyArc);
    Task<DeleteOutcome> DeleteAsync(int id);
}
