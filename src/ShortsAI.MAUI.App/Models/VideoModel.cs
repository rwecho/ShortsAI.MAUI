namespace ShortsAI.MAUI.App.Models;

public class VideoModel
{
    public string Id { get; set; }
    public string VideoUrl { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string AuthorName { get; set; }
    public string AuthorHandle { get; set; }
    public string AuthorAvatar { get; set; }
    public string Likes { get; set; }
    public string Comments { get; set; }
    public string Shares { get; set; }
    public string MusicName { get; set; }
    public bool IsLiked { get; set; }
    public bool IsBookmarked { get; set; }
}
