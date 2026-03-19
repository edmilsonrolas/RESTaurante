using MauiAppR.ViewModel;

namespace MauiAppR;

public partial class PratosPage : ContentPage
{
    private readonly PratosViewModel _vm;
	public PratosPage(PratosViewModel vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.InitializeAsync();
    }
}