namespace MusicService;

public class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string BandName { get; set; } = string.Empty;
    public int BandCreationYear { get; set; }
    public int PublicationYear { get; set; }
    public int LengthInMinutes { get; set; }
}
