namespace ShortsAI.MAUI.App.Controls;

public partial class VideoInfoOverlay : ContentView
{
	public static readonly BindableProperty AuthorHandleProperty = BindableProperty.Create(nameof(AuthorHandle), typeof(string), typeof(VideoInfoOverlay), string.Empty);
	public static readonly BindableProperty DescriptionProperty = BindableProperty.Create(nameof(Description), typeof(string), typeof(VideoInfoOverlay), string.Empty);
	public static readonly BindableProperty MusicNameProperty = BindableProperty.Create(nameof(MusicName), typeof(string), typeof(VideoInfoOverlay), string.Empty);

	public string AuthorHandle
	{
		get => (string)GetValue(AuthorHandleProperty);
		set => SetValue(AuthorHandleProperty, value);
	}

	public string Description
	{
		get => (string)GetValue(DescriptionProperty);
		set => SetValue(DescriptionProperty, value);
	}

	public string MusicName
	{
		get => (string)GetValue(MusicNameProperty);
		set => SetValue(MusicNameProperty, value);
	}

	public VideoInfoOverlay()
	{
		InitializeComponent();
	}
}