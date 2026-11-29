namespace ProjectMusicLibraryController.Entities;

public class Track
{
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public TimeSpan? Duration { get; set; }
    public int? TrackNumber { get; set; }
    public int? AlbumId { get; set; }
    public Album? Album { get; set; }
}