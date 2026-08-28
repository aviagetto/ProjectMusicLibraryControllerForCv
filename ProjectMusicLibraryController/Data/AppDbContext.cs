using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Entities;
namespace ProjectMusicLibraryController.Data;

public class AppDbContext : DbContext
{
    public DbSet<Artist>  Artists { get; set; }
    public DbSet<Album>  Albums { get; set; }
    public DbSet<Genre>  Genres { get; set; }
    public DbSet<Track> Tracks { get; set; }
    public DbSet<User> Users { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Album>()
            .Property(a => a.ReleaseDate)
            .HasColumnType("timestamp without time zone");
    }
}