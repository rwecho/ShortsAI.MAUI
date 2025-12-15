using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace ShortsAI.MAUI.App.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    public ObservableCollection<string> Videos { get; } = new();

    public HomeViewModel()
    {
        Title = "Home";
        Videos.Add("https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/BigBuckBunny.mp4");
    }

    [RelayCommand]
    async Task Refresh()
    {
        IsBusy = true;
        await Task.Delay(2000); // Simulate refresh
        IsBusy = false;
    }
}