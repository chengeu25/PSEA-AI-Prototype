using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Data;
using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Services.AoT;

public class CharacterService : ICharacterService
{
    private readonly AppDbContext _db;

    public CharacterService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Character>> GetAllAsync() =>
        await _db.Characters.ToListAsync();

    public async Task<Character?> GetByIdAsync(int id) =>
        await _db.Characters.FindAsync(id);

    public async Task<Character> CreateAsync(Character character)
    {
        _db.Characters.Add(character);
        await _db.SaveChangesAsync();
        return character;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var character = await _db.Characters.FindAsync(id);

        if (character is null)
            return false;

        _db.Characters.Remove(character);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<CharacterImage?> UploadImageAsync(int characterId, byte[] imageData, string contentType)
    {
        var character = await _db.Characters.FindAsync(characterId);

        if (character is null)
            return null;

        var existing = await _db.CharacterImages
            .FirstOrDefaultAsync(ci => ci.CharacterID == characterId);

        if (existing is not null)
        {
            existing.ImageData = imageData;
            existing.ContentType = contentType;
            existing.UploadedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return existing;
        }

        var image = new CharacterImage
        {
            CharacterID = characterId,
            ImageData = imageData,
            ContentType = contentType
        };

        _db.CharacterImages.Add(image);
        await _db.SaveChangesAsync();

        return image;
    }

    public async Task<CharacterImage?> GetImageAsync(int characterId) =>
        await _db.CharacterImages.FirstOrDefaultAsync(ci => ci.CharacterID == characterId);
}
