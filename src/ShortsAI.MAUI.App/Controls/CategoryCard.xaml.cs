using MauiIcons.Material;

namespace ShortsAI.MAUI.App.Controls;

public partial class CategoryCard : ContentView
{
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(nameof(Title), typeof(string), typeof(CategoryCard), string.Empty);
    public static readonly BindableProperty CountProperty = BindableProperty.Create(nameof(Count), typeof(string), typeof(CategoryCard), string.Empty);
    public static readonly BindableProperty IconProperty = BindableProperty.Create(nameof(Icon), typeof(MaterialIcons), typeof(CategoryCard), MaterialIcons.Help); // Changed to MaterialIcons enum
    public static readonly BindableProperty ColorProperty = BindableProperty.Create(nameof(Color), typeof(Color), typeof(CategoryCard), Colors.Gray);
    public static readonly BindableProperty DarkColorProperty = BindableProperty.Create(nameof(DarkColor), typeof(Color), typeof(CategoryCard), Colors.DarkGray);

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Count
    {
        get => (string)GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    public MaterialIcons Icon
    {
        get => (MaterialIcons)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public Color Color
    {
        get => (Color)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public Color DarkColor
    {
        get => (Color)GetValue(DarkColorProperty);
        set => SetValue(DarkColorProperty, value);
    }

    public CategoryCard()
    {
        InitializeComponent();
    }
}
