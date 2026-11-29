namespace ProjectMusicLibraryController.Entities;

public class Album
{
    public int Id { get; set; }
    public string? Title { get; set; } = string.Empty;
    public int? ArtistId { get; set; }
    public Artist? Artist { get; set; }
    public List<Track>? Tracks { get; set; } = new List<Track>();
    public DateTime? ReleaseDate { get; set; }
}