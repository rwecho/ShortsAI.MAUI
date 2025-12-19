namespace ShortsAI.MAUI.App.Models;

public enum FeedContentType
{
    Video,
    Text,
    Music,
    ImageText
}

public class FeedItemModel
{
    public string Id { get; set; } = string.Empty;
    public FeedContentType Type { get; set; }

    // Common Content
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty; // Used for Text content too
    public string ContentUrl { get; set; } = string.Empty; // VideoUrl or ImageUrl
    public string CoverImageUrl { get; set; } = string.Empty; // For Music/Video cover

    // Author Info
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorHandle { get; set; } = string.Empty;
    public string AuthorAvatar { get; set; } = string.Empty;

    // Stats
    public string Likes { get; set; } = string.Empty;
    public string Comments { get; set; } = string.Empty;
    public string Shares { get; set; } = string.Empty;

    // Music Info
    public string MusicName { get; set; } = string.Empty;
    public string MusicAuthor { get; set; } = string.Empty;
    public string MusicCoverUrl { get; set; } = string.Empty;

    // State
    public bool IsLiked { get; set; }
    public bool IsBookmarked { get; set; }

    // Specific for Text/Quote
    public string Quote { get; set; } = string.Empty;
    public Color BackgroundColor { get; set; } = Colors.Transparent; // For Text posts
}
