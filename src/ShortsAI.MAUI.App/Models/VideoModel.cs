namespace ShortsAI.MAUI.App.Models;

public class VideoModel
{
    public string Id { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorHandle { get; set; } = string.Empty;
    public string AuthorAvatar { get; set; } = string.Empty;
    public string Likes { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string Shares { get; set; } = string.Empty;
    public string MusicName { get; set; } = string.Empty;
    public bool IsLiked { get; set; }
    public bool IsBookmarked { get; set; }
}
