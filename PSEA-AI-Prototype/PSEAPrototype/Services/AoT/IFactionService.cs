using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public interface IFactionService
{
    Task<IEnumerable<Faction>> GetAllAsync();
    Task<Faction?> GetByIdAsync(int id);
    Task<Faction> CreateAsync(Faction faction);
    Task<DeleteOutcome> DeleteAsync(int id);
}
