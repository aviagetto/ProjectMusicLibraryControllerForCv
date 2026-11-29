namespace ProjectMusicLibraryController.Optionals;

public class Optional<T>
{
    public bool IsSpecified { get; set; } = false;
    public T? Value { get; set; }
    public Optional() {}

}
