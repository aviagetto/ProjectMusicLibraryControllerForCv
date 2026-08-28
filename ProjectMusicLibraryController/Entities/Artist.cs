namespace ProjectMusicLibraryController.Entities;

public class Artist
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Country { get; set; }
    public ICollection<Album> Albums { get; set; } = new List<Album>();
    public ICollection<Genre> Genres { get; set; } = new List<Genre>();
}