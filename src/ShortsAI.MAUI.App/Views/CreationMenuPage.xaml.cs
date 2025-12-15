namespace ShortsAI.MAUI.App.Views;

public partial class CreationMenuPage : ContentPage
{
    public CreationMenuPage()
    {
        InitializeComponent();
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        // Close the modal
        await Navigation.PopModalAsync();
    }
}