using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Data;

public static class AoTSeedData
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await SeedFactionsAsync(db);
        await SeedStoryArcsAsync(db);
        await SeedSeasonsAsync(db);
        await SeedCharactersAsync(db);
        await SeedEpisodesAsync(db);
        await SeedTitansAsync(db);
    }

    private static async Task SeedFactionsAsync(AppDbContext db)
    {
        if (await db.Factions.AnyAsync())
            return;

        db.Factions.AddRange(
            new Faction { Name = "Survey Corps" },
            new Faction { Name = "Garrison" },
            new Faction { Name = "Military Police" },
            new Faction { Name = "Marley" },
            new Faction { Name = "Warriors" },
            new Faction { Name = "Yeagerists" }
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedStoryArcsAsync(AppDbContext db)
    {
        if (await db.StoryArcs.AnyAsync())
            return;

        db.StoryArcs.AddRange(
            new StoryArc { Name = "Battle of Trost District" },
            new StoryArc { Name = "Female Titan Arc" },
            new StoryArc { Name = "Warrior Village Arc" },
            new StoryArc { Name = "Clash of the Titans" },
            new StoryArc { Name = "Uprising Arc" },
            new StoryArc { Name = "Return to Shiganshina Arc" },
            new StoryArc { Name = "Marley Arc" },
            new StoryArc { Name = "War for Paradis Arc" }
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedSeasonsAsync(AppDbContext db)
    {
        if (await db.Seasons.AnyAsync())
            return;

        db.Seasons.AddRange(
            new Season { SeasonNumber = 1, Director = "Tetsuro Araki", Producer = "Production I.G", EpisodeCount = 25, ReleaseYear = 2013, Studio = "Wit Studio" },
            new Season { SeasonNumber = 2, Director = "Tetsuro Araki", Producer = "Production I.G", EpisodeCount = 12, ReleaseYear = 2017, Studio = "Wit Studio" },
            new Season { SeasonNumber = 3, Director = "Tetsuro Araki", Producer = "Production I.G", EpisodeCount = 22, ReleaseYear = 2018, Studio = "Wit Studio" },
            new Season { SeasonNumber = 4, Director = "Yuichiro Hayashi", Producer = "MAPPA", EpisodeCount = 28, ReleaseYear = 2020, Studio = "MAPPA" }
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedCharactersAsync(AppDbContext db)
    {
        if (await db.Characters.AnyAsync())
            return;

        var factionIds = await db.Factions.ToDictionaryAsync(f => f.Name, f => f.FactionID);

        db.Characters.AddRange(
            new Character { Name = "Eren Yeager", FactionID = factionIds["Yeagerists"], IsAlive = false, IsVillain = true, AbilityDesc = "Attack Titan and Founding Titan shifter" },
            new Character { Name = "Mikasa Ackerman", FactionID = factionIds["Survey Corps"], IsAlive = true, IsVillain = false, AbilityDesc = "Ackerman bloodline; elite close-combat soldier" },
            new Character { Name = "Armin Arlert", FactionID = factionIds["Survey Corps"], IsAlive = true, IsVillain = false, AbilityDesc = "Colossal Titan shifter; strategist" },
            new Character { Name = "Levi Ackerman", FactionID = factionIds["Survey Corps"], IsAlive = true, IsVillain = false, AbilityDesc = "Humanity's strongest soldier" },
            new Character { Name = "Erwin Smith", FactionID = factionIds["Survey Corps"], IsAlive = false, IsVillain = false, AbilityDesc = "Former Survey Corps commander" },
            new Character { Name = "Hange Zoe", FactionID = factionIds["Survey Corps"], IsAlive = false, IsVillain = false, AbilityDesc = "Squad leader and Titan researcher" },
            new Character { Name = "Historia Reiss", FactionID = factionIds["Survey Corps"], IsAlive = true, IsVillain = false, AbilityDesc = "True heir to the Reiss royal bloodline" },
            new Character { Name = "Jean Kirstein", FactionID = factionIds["Survey Corps"], IsAlive = true, IsVillain = false, AbilityDesc = "104th Cadet Corps; skilled squad leader" },
            new Character { Name = "Sasha Blouse", FactionID = factionIds["Survey Corps"], IsAlive = false, IsVillain = false, AbilityDesc = "104th Cadet Corps; expert marksman" },
            new Character { Name = "Connie Springer", FactionID = factionIds["Survey Corps"], IsAlive = true, IsVillain = false, AbilityDesc = "104th Cadet Corps soldier" },
            new Character { Name = "Reiner Braun", FactionID = factionIds["Warriors"], IsAlive = true, IsVillain = true, AbilityDesc = "Armored Titan shifter" },
            new Character { Name = "Bertholdt Hoover", FactionID = factionIds["Warriors"], IsAlive = false, IsVillain = true, AbilityDesc = "Original Colossal Titan shifter" },
            new Character { Name = "Annie Leonhart", FactionID = factionIds["Warriors"], IsAlive = true, IsVillain = true, AbilityDesc = "Female Titan shifter" },
            new Character { Name = "Zeke Yeager", FactionID = factionIds["Warriors"], IsAlive = false, IsVillain = true, AbilityDesc = "Beast Titan shifter" },
            new Character { Name = "Pieck Finger", FactionID = factionIds["Warriors"], IsAlive = true, IsVillain = false, AbilityDesc = "Cart Titan shifter" },
            new Character { Name = "Porco Galliard", FactionID = factionIds["Warriors"], IsAlive = false, IsVillain = true, AbilityDesc = "Jaw Titan shifter" },
            new Character { Name = "Gabi Braun", FactionID = factionIds["Warriors"], IsAlive = true, IsVillain = false, AbilityDesc = "Warrior candidate; Reiner's cousin" },
            new Character { Name = "Theo Magath", FactionID = factionIds["Marley"], IsAlive = true, IsVillain = false, AbilityDesc = "Marleyan military commander" },
            new Character { Name = "Floch Forster", FactionID = factionIds["Yeagerists"], IsAlive = false, IsVillain = true, AbilityDesc = "104th Cadet Corps turned fanatical Yeagerist leader" },
            new Character { Name = "Dot Pixis", FactionID = factionIds["Garrison"], IsAlive = false, IsVillain = false, AbilityDesc = "Garrison commander of Wall Rose" }
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedEpisodesAsync(AppDbContext db)
    {
        if (await db.Episodes.AnyAsync())
            return;

        var seasonIds = await db.Seasons.ToDictionaryAsync(s => s.SeasonNumber, s => s.SeasonID);
        var arcIds = await db.StoryArcs.ToDictionaryAsync(a => a.Name, a => a.ArcID);

        db.Episodes.AddRange(
            new Episode { SeasonID = seasonIds[1], ArcID = arcIds["Battle of Trost District"], Title = "To You, in 2000 Years: The Fall of Shiganshina, Part 1", EpisodeNumber = 1, AirDate = new DateTime(2013, 4, 7, 0, 0, 0, DateTimeKind.Utc) },
            new Episode { SeasonID = seasonIds[1], ArcID = arcIds["Battle of Trost District"], Title = "That Day: The Fall of Shiganshina, Part 2", EpisodeNumber = 2, AirDate = new DateTime(2013, 4, 14, 0, 0, 0, DateTimeKind.Utc) },
            new Episode { SeasonID = seasonIds[2], ArcID = arcIds["Warrior Village Arc"], Title = "Beast Titan", EpisodeNumber = 1, AirDate = new DateTime(2017, 4, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Episode { SeasonID = seasonIds[2], ArcID = arcIds["Warrior Village Arc"], Title = "I'm Home", EpisodeNumber = 2, AirDate = new DateTime(2017, 4, 9, 0, 0, 0, DateTimeKind.Utc) },
            new Episode { SeasonID = seasonIds[3], ArcID = arcIds["Uprising Arc"], Title = "Smoke Signal", EpisodeNumber = 1, AirDate = new DateTime(2018, 7, 22, 0, 0, 0, DateTimeKind.Utc) },
            new Episode { SeasonID = seasonIds[3], ArcID = arcIds["Uprising Arc"], Title = "Historia", EpisodeNumber = 2, AirDate = new DateTime(2018, 7, 29, 0, 0, 0, DateTimeKind.Utc) },
            new Episode { SeasonID = seasonIds[4], ArcID = arcIds["Marley Arc"], Title = "The Other Side of the Sea", EpisodeNumber = 1, AirDate = new DateTime(2020, 12, 7, 0, 0, 0, DateTimeKind.Utc) },
            new Episode { SeasonID = seasonIds[4], ArcID = arcIds["Marley Arc"], Title = "Midnight Sun", EpisodeNumber = 2, AirDate = new DateTime(2020, 12, 13, 0, 0, 0, DateTimeKind.Utc) }
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedTitansAsync(AppDbContext db)
    {
        if (await db.Titans.AnyAsync())
            return;

        var characterIds = await db.Characters.ToDictionaryAsync(c => c.Name, c => c.CharacterID);

        db.Titans.AddRange(
            new Titan { TitanName = "Founding Titan", TitanType = "Nine Titans", ShifterCharacterID = characterIds["Eren Yeager"] },
            new Titan { TitanName = "Attack Titan", TitanType = "Nine Titans", ShifterCharacterID = characterIds["Eren Yeager"] },
            new Titan { TitanName = "Colossal Titan", TitanType = "Nine Titans", ShifterCharacterID = characterIds["Armin Arlert"] },
            new Titan { TitanName = "Armored Titan", TitanType = "Nine Titans", ShifterCharacterID = characterIds["Reiner Braun"] },
            new Titan { TitanName = "Female Titan", TitanType = "Nine Titans", ShifterCharacterID = characterIds["Annie Leonhart"] },
            new Titan { TitanName = "Beast Titan", TitanType = "Nine Titans", ShifterCharacterID = characterIds["Zeke Yeager"] },
            new Titan { TitanName = "Cart Titan", TitanType = "Nine Titans", ShifterCharacterID = characterIds["Pieck Finger"] },
            new Titan { TitanName = "Jaw Titan", TitanType = "Nine Titans", ShifterCharacterID = characterIds["Porco Galliard"] },
            new Titan { TitanName = "War Hammer Titan", TitanType = "Nine Titans", ShifterCharacterID = null }
        );

        await db.SaveChangesAsync();
    }
}
