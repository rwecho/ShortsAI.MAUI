using MauiIcons.Material;

namespace ShortsAI.MAUI.App.Controls;

public partial class ToolCard : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(nameof(Title), typeof(string), typeof(ToolCard), string.Empty);
    public static readonly BindableProperty SubtitleProperty = BindableProperty.Create(nameof(Subtitle), typeof(string), typeof(ToolCard), string.Empty);
    public static readonly BindableProperty IconProperty = BindableProperty.Create(nameof(Icon), typeof(MaterialIcons), typeof(ToolCard), MaterialIcons.Help);
    public static readonly BindableProperty IconColorProperty = BindableProperty.Create(nameof(IconColor), typeof(Color), typeof(ToolCard), Colors.Gray);
    public static readonly BindableProperty IconBgColorProperty = BindableProperty.Create(nameof(IconBgColor), typeof(Color), typeof(ToolCard), Colors.DarkGray);

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public MaterialIcons Icon
    {
        get => (MaterialIcons)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public Color IconColor
    {
        get => (Color)GetValue(IconColorProperty);
        set => SetValue(IconColorProperty, value);
    }

    public Color IconBgColor
    {
        get => (Color)GetValue(IconBgColorProperty);
        set => SetValue(IconBgColorProperty, value);
    }

    public ToolCard()
    {
        InitializeComponent();
    }
}
