namespace ShortsAI.MAUI.App.Controls;

public partial class InteractionSidebar : ContentView
{
	public static readonly BindableProperty LikesProperty = BindableProperty.Create(nameof(Likes), typeof(string), typeof(InteractionSidebar), "0");
	public static readonly BindableProperty CommentsProperty = BindableProperty.Create(nameof(Comments), typeof(string), typeof(InteractionSidebar), "0");
	public static readonly BindableProperty SharesProperty = BindableProperty.Create(nameof(Shares), typeof(string), typeof(InteractionSidebar), "0");
	public static readonly BindableProperty AvatarProperty = BindableProperty.Create(nameof(Avatar), typeof(string), typeof(InteractionSidebar), string.Empty);
	public static readonly BindableProperty IsLikedProperty = BindableProperty.Create(nameof(IsLiked), typeof(bool), typeof(InteractionSidebar), false);
	public static readonly BindableProperty IsBookmarkedProperty = BindableProperty.Create(nameof(IsBookmarked), typeof(bool), typeof(InteractionSidebar), false);

	public string Likes
	{
		get => (string)GetValue(LikesProperty);
		set => SetValue(LikesProperty, value);
	}

	public string Comments
	{
		get => (string)GetValue(CommentsProperty);
		set => SetValue(CommentsProperty, value);
	}

	public string Shares
	{
		get => (string)GetValue(SharesProperty);
		set => SetValue(SharesProperty, value);
	}

	public string Avatar
	{
		get => (string)GetValue(AvatarProperty);
		set => SetValue(AvatarProperty, value);
	}

	public bool IsLiked
	{
		get => (bool)GetValue(IsLikedProperty);
		set => SetValue(IsLikedProperty, value);
	}

	public bool IsBookmarked
	{
		get => (bool)GetValue(IsBookmarkedProperty);
		set => SetValue(IsBookmarkedProperty, value);
	}

	public InteractionSidebar()
	{
		InitializeComponent();
	}
}