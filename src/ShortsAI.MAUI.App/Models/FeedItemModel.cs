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
    public string Id { get; set; }
    public FeedContentType Type { get; set; }

    // Common Content
    public string Title { get; set; }
    public string Description { get; set; } // Used for Text content too
    public string ContentUrl { get; set; } // VideoUrl or ImageUrl
    public string CoverImageUrl { get; set; } // For Music/Video cover

    // Author Info
    public string AuthorName { get; set; }
    public string AuthorHandle { get; set; }
    public string AuthorAvatar { get; set; }

    // Stats
    public string Likes { get; set; }
    public string Comments { get; set; }
    public string Shares { get; set; }

    // Music Info
    public string MusicName { get; set; }
    public string MusicAuthor { get; set; }
    public string MusicCoverUrl { get; set; }

    // State
    public bool IsLiked { get; set; }
    public bool IsBookmarked { get; set; }

    // Specific for Text/Quote
    public string Quote { get; set; }
    public Color BackgroundColor { get; set; } // For Text posts
}
