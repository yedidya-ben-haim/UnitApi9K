using Microsoft.EntityFrameworkCore;
using UnitApi9K.Models;

namespace UnitApi9K.Data;

public class Unit9KDbContext : DbContext
{
    public Unit9KDbContext(DbContextOptions<Unit9KDbContext> options)
        : base(options)
    {
    }

    

    public DbSet<Handler> Handlers { get; set; } = null!;
    public DbSet<Dog> Dogs { get; set; } = null!;
    public DbSet<TrainingSession> TrainingSessions { get; set; } = null!;
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Handler>()
            .HasOne(e => e.Dog)
            .WithOne(e => e.Handler)
            .HasForeignKey<Dog>(e => e.HandlerId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Handler>()
            .HasIndex(e => e.PersonalNumber)
            .IsUnique();

        modelBuilder.Entity<TrainingSession>()
            .HasOne(e => e.Dog)
            .WithMany(e => e.TrainingSessions)
            .HasForeignKey(e => e.DogId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Dog>()
            .HasIndex(e => e.MicrochipId)
            .IsUnique();
    }


}
