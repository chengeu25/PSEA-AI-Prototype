using Microsoft.EntityFrameworkCore;
using PSEAPrototype.Models;
using PSEAPrototype.Models.AoT;

namespace PSEAPrototype.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Faction> Factions => Set<Faction>();
    public DbSet<StoryArc> StoryArcs => Set<StoryArc>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Episode> Episodes => Set<Episode>();
    public DbSet<Character> Characters => Set<Character>();
    public DbSet<Appearance> Appearances => Set<Appearance>();
    public DbSet<Titan> Titans => Set<Titan>();
    public DbSet<CharacterImage> CharacterImages => Set<CharacterImage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Character>()
            .HasOne<Faction>()
            .WithMany()
            .HasForeignKey(c => c.FactionID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Episode>()
            .HasOne<Season>()
            .WithMany()
            .HasForeignKey(e => e.SeasonID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Episode>()
            .HasOne<StoryArc>()
            .WithMany()
            .HasForeignKey(e => e.ArcID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appearance>()
            .HasOne<Episode>()
            .WithMany()
            .HasForeignKey(a => a.EpisodeID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Appearance>()
            .HasOne<Character>()
            .WithMany()
            .HasForeignKey(a => a.CharacterID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Titan>()
            .HasOne<Character>()
            .WithMany()
            .HasForeignKey(t => t.ShifterCharacterID)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<CharacterImage>()
            .HasOne<Character>()
            .WithMany()
            .HasForeignKey(ci => ci.CharacterID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CharacterImage>()
            .Property(ci => ci.ImageData)
            .HasColumnType("varbinary(max)");
    }
}
