using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppR.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        [RelayCommand]
        async Task GoToPratos()
        {
            await Shell.Current.GoToAsync(nameof(PratosPage));
        }
    }
}
