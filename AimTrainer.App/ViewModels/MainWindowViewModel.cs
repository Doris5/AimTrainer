using CommunityToolkit.Mvvm.ComponentModel;

namespace AimTrainer.App.ViewModels
{
    public sealed partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty] private string title = "AimTrainer";
    }
}
