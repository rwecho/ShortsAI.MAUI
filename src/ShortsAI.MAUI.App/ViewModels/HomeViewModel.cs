using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShortsAI.MAUI.App.Models;
using System.Collections.ObjectModel;

namespace ShortsAI.MAUI.App.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    public ObservableCollection<FeedItemModel> FeedItems { get; } = new();

    public HomeViewModel()
    {
        Title = "Home";
        LoadFeed();
    }

    private void LoadFeed()
    {
        // 1. Video Item
        FeedItems.Add(new FeedItemModel
        {
            Id = "1",
            Type = FeedContentType.Video,
            ContentUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4",
            Title = "Big Buck Bunny",
            Description = "A large and lovable rabbit deals with three tiny bullies.",
            AuthorName = "Blender Foundation",
            AuthorHandle = "@blender_org",
            AuthorAvatar = "avatar_placeholder.png",
            Likes = "12.5w",
            Comments = "1.2k",
            Shares = "5.1w",
            MusicName = "Original Sound - Blender",
            IsLiked = false,
            IsBookmarked = false
        });

        // 2. Text/Quote Item
        FeedItems.Add(new FeedItemModel
        {
            Id = "2",
            Type = FeedContentType.Text,
            Quote = "后来，我们什么都有了，\n却唯独没有了我们。",
            Description = "适合深夜发的emo文案，拿去不谢 #文案 #情感 #深夜",
            AuthorName = "Copywriting Master",
            AuthorHandle = "@Copywriting_Master",
            AuthorAvatar = "avatar_placeholder.png",
            Likes = "4.2w",
            Comments = "850",
            Shares = "1.2w",
            MusicName = "Sad Piano - Emotional",
            IsLiked = true,
            IsBookmarked = true
        });

        // 3. Music Item
        FeedItems.Add(new FeedItemModel
        {
            Id = "3",
            Type = FeedContentType.Music,
            CoverImageUrl = "dotnet_bot.png", // Placeholder
            Title = "综艺感“哇哦”音效",
            Description = "综艺感“哇哦”音效，适用于转场和震惊时刻 #音效 #剪辑素材",
            AuthorName = "SoundEffect Hub",
            AuthorHandle = "@SoundEffect_Hub",
            AuthorAvatar = "avatar_placeholder.png",
            Likes = "8.9w",
            Comments = "3.4k",
            Shares = "1.5w",
            MusicName = "Wow Sound Effect",
            IsLiked = false,
            IsBookmarked = false
        });

        // 4. Another Video
        FeedItems.Add(new FeedItemModel
        {
            Id = "4",
            Type = FeedContentType.Video,
            ContentUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ElephantsDream.mp4",
            Title = "Elephants Dream",
            Description = "The world's first open movie.",
            AuthorName = "Orange Open Movie Project",
            AuthorHandle = "@orange_project",
            AuthorAvatar = "avatar_placeholder.png",
            Likes = "8.9w",
            Comments = "850",
            Shares = "2.3w",
            MusicName = "Dreamy Beats - Orange",
            IsLiked = true,
            IsBookmarked = true
        });
    }

    [RelayCommand]
    async Task Refresh()
    {
        IsBusy = true;
        await Task.Delay(2000); // Simulate refresh
        IsBusy = false;
    }

    [RelayCommand]
    async Task LoadMore()
    {
        // Simulate loading more videos
        await Task.Delay(1000);
        FeedItems.Add(new FeedItemModel
        {
            Id = Guid.NewGuid().ToString(),
            Type = FeedContentType.Video,
            ContentUrl = "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/TearsOfSteel.mp4",
            Title = "Tears of Steel",
            Description = "Tears of Steel was realized with crowd-funding.",
            AuthorName = "Blender Foundation",
            AuthorHandle = "@blender_org",
            AuthorAvatar = "avatar_placeholder.png",
            Likes = "15.2w",
            Comments = "2.1k",
            Shares = "6.7w",
            MusicName = "Sci-Fi Sound - Tears",
            IsLiked = false,
            IsBookmarked = false
        });
    }
}