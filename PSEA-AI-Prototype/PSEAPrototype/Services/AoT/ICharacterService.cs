using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public interface ICharacterService
{
    Task<IEnumerable<Character>> GetAllAsync();
    Task<Character?> GetByIdAsync(int id);
    Task<Character> CreateAsync(Character character);
    Task<bool> DeleteAsync(int id);
    Task<CharacterImage?> UploadImageAsync(int characterId, byte[] imageData, string contentType);
    Task<CharacterImage?> GetImageAsync(int characterId);
}
