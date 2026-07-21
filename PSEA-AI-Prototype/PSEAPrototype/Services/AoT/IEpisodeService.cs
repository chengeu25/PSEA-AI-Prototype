using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public interface IEpisodeService
{
    Task<IEnumerable<Episode>> GetAllAsync();
    Task<Episode?> GetByIdAsync(int id);
    Task<Episode> CreateAsync(Episode episode);
    Task<bool> DeleteAsync(int id);
}
