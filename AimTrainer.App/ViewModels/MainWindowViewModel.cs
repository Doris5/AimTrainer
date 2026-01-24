using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AimTrainer.App.ViewModels
{
    public sealed partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty] private string title = "AimTrainer";
    }
}
