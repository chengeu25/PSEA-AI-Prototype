using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public interface ISeasonService
{
    Task<IEnumerable<Season>> GetAllAsync();
    Task<Season?> GetByIdAsync(int id);
    Task<Season> CreateAsync(Season season);
    Task<bool> DeleteAsync(int id);
}
