using Microsoft.EntityFrameworkCore;
using RpgApp.Shared.Models;

namespace RpgApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Character> Characters => Set<Character>();
    public DbSet<Party> Parties => Set<Party>();
    public DbSet<Battle> Battles => Set<Battle>();
    public DbSet<BattleRound> BattleRounds => Set<BattleRound>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Character>()
            .HasDiscriminator<string>("CharacterType")
            .HasValue<Warrior>("Warrior")
            .HasValue<Mage>("Mage")
            .HasValue<Rogue>("Rogue");

        modelBuilder.Entity<Character>()
            .Property(c => c.Gold)
            .HasConversion<double>();

        modelBuilder.Entity<Character>()
            .HasOne(c => c.Party)
            .WithMany(p => p.Members)
            .HasForeignKey(c => c.PartyId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Battle>()
            .HasMany(b => b.Rounds)
            .WithOne()
            .HasForeignKey(r => r.BattleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Battle>()
            .HasOne(b => b.PartyA)
            .WithMany()
            .HasForeignKey(b => b.PartyAId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Battle>()
            .HasOne(b => b.PartyB)
            .WithMany()
            .HasForeignKey(b => b.PartyBId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}