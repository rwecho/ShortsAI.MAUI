using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace ShortsAI.MAUI.App.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    [ObservableProperty]
    private UserProfile profile;

    [ObservableProperty]
    private UserStats stats;

    [ObservableProperty]
    private ObservableCollection<UserContent> contentItems;

    public ProfileViewModel()
    {
        Profile = new UserProfile
        {
            Name = "@Jason_Creative",
            Id = "jason_9921",
            Bio = "独立视频剪辑师 ✂️ | 专注高质量 B-roll 分享 | 合作请私信",
            Avatar = "Person" // Using Icon name for now as per XAML
        };

        Stats = new UserStats
        {
            Likes = "8.5w",
            Following = "42",
            Followers = "1.2k",
            Downloads = "320"
        };

        ContentItems = new ObservableCollection<UserContent>
        {
            new UserContent { Color = Color.FromArgb("#333") },
            new UserContent { Color = Color.FromArgb("#444") },
            new UserContent { Color = Color.FromArgb("#555") },
            new UserContent { Color = Color.FromArgb("#444") },
            new UserContent { Color = Color.FromArgb("#555") },
            new UserContent { Color = Color.FromArgb("#333") }
        };
    }
}

public class UserProfile
{
    public string Name { get; set; }
    public string Id { get; set; }
    public string Bio { get; set; }
    public string Avatar { get; set; }
}

public class UserStats
{
    public string Likes { get; set; }
    public string Following { get; set; }
    public string Followers { get; set; }
    public string Downloads { get; set; }
}

public class UserContent
{
    public Color Color { get; set; } // Using Color for placeholder
}
