namespace LibrarydotNET.Entities;

public class LibraryEntity
{
    public int id { get; set; }
    public string Title { get; set; } = default;
    public string Author { get; set; } = default;
    public string? Description { get; set; }
    public string ISBN { get; set; } = default;
    public int amount { get; set; } = default;
    public bool isBorrowed { get; set; } = false;
}