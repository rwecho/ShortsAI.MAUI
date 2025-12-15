namespace ShortsAI.MAUI.App.Controls;

public partial class TrendingListItem : ContentView
{
    public static readonly BindableProperty RankProperty = BindableProperty.Create(nameof(Rank), typeof(string), typeof(TrendingListItem), string.Empty);
    public static readonly BindableProperty RankColorProperty = BindableProperty.Create(nameof(RankColor), typeof(Color), typeof(TrendingListItem), Colors.Gray);
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(nameof(Title), typeof(string), typeof(TrendingListItem), string.Empty);
    public static readonly BindableProperty TagProperty = BindableProperty.Create(nameof(Tag), typeof(string), typeof(TrendingListItem), string.Empty);
    public static readonly BindableProperty TagColorProperty = BindableProperty.Create(nameof(TagColor), typeof(Color), typeof(TrendingListItem), Colors.Gray);
    public static readonly BindableProperty StatsProperty = BindableProperty.Create(nameof(Stats), typeof(string), typeof(TrendingListItem), string.Empty);
    public static readonly BindableProperty IsNewProperty = BindableProperty.Create(nameof(IsNew), typeof(bool), typeof(TrendingListItem), false);

    public string Rank
    {
        get => (string)GetValue(RankProperty);
        set => SetValue(RankProperty, value);
    }

    public Color RankColor
    {
        get => (Color)GetValue(RankColorProperty);
        set => SetValue(RankColorProperty, value);
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Tag
    {
        get => (string)GetValue(TagProperty);
        set => SetValue(TagProperty, value);
    }

    public Color TagColor
    {
        get => (Color)GetValue(TagColorProperty);
        set => SetValue(TagColorProperty, value);
    }

    public string Stats
    {
        get => (string)GetValue(StatsProperty);
        set => SetValue(StatsProperty, value);
    }

    public bool IsNew
    {
        get => (bool)GetValue(IsNewProperty);
        set => SetValue(IsNewProperty, value);
    }

    public TrendingListItem()
    {
        InitializeComponent();
    }
}
