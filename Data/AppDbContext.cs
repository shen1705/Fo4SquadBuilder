using Fo4SquadBuilder.Models;
using Microsoft.EntityFrameworkCore;

namespace Fo4SquadBuilder.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamPlayer> TeamPlayers => Set<TeamPlayer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Season>()
            .HasIndex(s => s.Code)
            .IsUnique();

        modelBuilder.Entity<Position>()
            .HasIndex(p => p.Code)
            .IsUnique();

        modelBuilder.Entity<Player>()
            .HasOne(p => p.Season)
            .WithMany(s => s.Players)
            .HasForeignKey(p => p.SeasonId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Player>()
            .HasOne(p => p.MainPosition)
            .WithMany(pos => pos.MainPlayers)
            .HasForeignKey(p => p.MainPositionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Bảng trung gian M-N: Composite Primary Key (TeamId, PlayerId)
        modelBuilder.Entity<TeamPlayer>()
            .HasKey(tp => new { tp.TeamId, tp.PlayerId });

        modelBuilder.Entity<TeamPlayer>()
            .HasOne(tp => tp.Team)
            .WithMany(t => t.TeamPlayers)
            .HasForeignKey(tp => tp.TeamId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TeamPlayer>()
            .HasOne(tp => tp.Player)
            .WithMany(p => p.TeamPlayers)
            .HasForeignKey(tp => tp.PlayerId)
            .OnDelete(DeleteBehavior.Cascade);

        // Bắt buộc Restrict trên SQL Server để tránh Multiple Cascade Paths
        modelBuilder.Entity<TeamPlayer>()
            .HasOne(tp => tp.AssignedPosition)
            .WithMany(pos => pos.AssignedTeamPlayers)
            .HasForeignKey(tp => tp.AssignedPositionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
