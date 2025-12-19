using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using MauiIcons.Material;

namespace ShortsAI.MAUI.App.ViewModels;

public partial class ToolsViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<ToolItem> postProcessingTools;

    [ObservableProperty]
    private ObservableCollection<ToolItem> contentOperationTools;

    public ToolsViewModel()
    {
        PostProcessingTools = new ObservableCollection<ToolItem>
        {
            new ToolItem { Title = "格式转换", Subtitle = "MP4 转 GIF/WebP", Icon = MaterialIcons.VideoFile, IconColor = Color.FromArgb("#42A5F5"), IconBgColor = Color.FromArgb("#1E2A38") },
            new ToolItem { Title = "智能裁切", Subtitle = "16:9 转 9:16", Icon = MaterialIcons.ContentCut, IconColor = Color.FromArgb("#FF7043"), IconBgColor = Color.FromArgb("#2D2018") },
            new ToolItem { Title = "音频提取", Subtitle = "提取视频背景声", Icon = MaterialIcons.MusicNote, IconColor = Color.FromArgb("#66BB6A"), IconBgColor = Color.FromArgb("#182B25") },
            new ToolItem { Title = "色彩提取", Subtitle = "生成视频色卡", Icon = MaterialIcons.Palette, IconColor = Color.FromArgb("#EC407A"), IconBgColor = Color.FromArgb("#2A1825") }
        };

        ContentOperationTools = new ObservableCollection<ToolItem>
        {
            new ToolItem { Title = "标题生成", Subtitle = "爆款标题助手", Icon = MaterialIcons.TextFields, IconColor = Color.FromArgb("#EF5350"), IconBgColor = Color.FromArgb("#2A1C20") },
            new ToolItem { Title = "封面制作", Subtitle = "智能封面设计", Icon = MaterialIcons.Image, IconColor = Color.FromArgb("#26C6DA"), IconBgColor = Color.FromArgb("#182830") }
        };
    }
}

public class ToolItem
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public MaterialIcons Icon { get; set; }
    public Color IconColor { get; set; } = Colors.Transparent;
    public Color IconBgColor { get; set; } = Colors.Transparent;
}
