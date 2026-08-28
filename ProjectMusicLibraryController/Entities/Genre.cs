using ProjectMusicLibraryController.Entities;

namespace ProjectMusicLibraryController;

public class Genre
{
    public int Id { get; set; }
    public string Name { get; set; } =  string.Empty;
    public ICollection<Artist> Artists { get; set; } = new List<Artist>();
}