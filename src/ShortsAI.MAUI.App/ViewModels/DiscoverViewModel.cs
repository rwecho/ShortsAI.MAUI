using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using MauiIcons.Material;

namespace ShortsAI.MAUI.App.ViewModels;

public partial class DiscoverViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<CategoryItem> categories;

    [ObservableProperty]
    private ObservableCollection<TrendingItem> trendingItems;

    public DiscoverViewModel()
    {
        Categories = new ObservableCollection<CategoryItem>
        {
            new CategoryItem { Title = "高清视频", Count = "20w+", Icon = MaterialIcons.VideoFile, Color = Color.FromArgb("#3F51B5"), DarkColor = Color.FromArgb("#5C6BC0") },
            new CategoryItem { Title = "音效/BGM", Count = "5w+", Icon = MaterialIcons.MusicNote, Color = Color.FromArgb("#00897B"), DarkColor = Color.FromArgb("#26A69A") },
            new CategoryItem { Title = "绿幕特效", Count = "1.2w", Icon = MaterialIcons.FlashOn, Color = Color.FromArgb("#673AB7"), DarkColor = Color.FromArgb("#7E57C2") },
            new CategoryItem { Title = "剪辑模板", Count = "8k+", Icon = MaterialIcons.Dashboard, Color = Color.FromArgb("#C62828"), DarkColor = Color.FromArgb("#E53935") }
        };

        TrendingItems = new ObservableCollection<TrendingItem>
        {
            new TrendingItem { Rank = "1", RankColor = Colors.Gold, Title = "卡点变装: 只有我最摇摆", Tag = "挑战", TagColor = Color.FromArgb("#222"), Stats = "🔥 2100w", IsNew = true },
            new TrendingItem { Rank = "2", RankColor = Colors.Silver, Title = "BGM: 悬溺 (加快版)", Tag = "音乐", TagColor = Color.FromArgb("#222"), Stats = "🎵 1850w", IsNew = false },
            new TrendingItem { Rank = "3", RankColor = Color.FromArgb("#CD7F32"), Title = "特效: 哭泣小猫", Tag = "特效", TagColor = Color.FromArgb("#222"), Stats = "✨ 980w", IsNew = true },
            new TrendingItem { Rank = "4", RankColor = Color.FromArgb("#666"), Title = "话题: 记录美好生活", Tag = "话题", TagColor = Color.FromArgb("#222"), Stats = "# 800w", IsNew = false }
        };
    }
}

public class CategoryItem
{
    public string Title { get; set; } = string.Empty;
    public string Count { get; set; } = string.Empty;
    public MaterialIcons Icon { get; set; }
    public Color Color { get; set; } = Colors.Transparent;
    public Color DarkColor { get; set; } = Colors.Transparent;
}

public class TrendingItem
{
    public string Rank { get; set; } = string.Empty;
    public Color RankColor { get; set; } = Colors.Transparent;
    public string Title { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
    public Color TagColor { get; set; } = Colors.Transparent;
    public string Stats { get; set; } = string.Empty;
    public bool IsNew { get; set; }
}
