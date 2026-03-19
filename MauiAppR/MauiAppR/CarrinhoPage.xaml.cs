using MauiAppR.ViewModel;

namespace MauiAppR;

public partial class CarrinhoPage : ContentPage
{
	private readonly CarrinhoViewModel _vm;
	public CarrinhoPage(CarrinhoViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = _vm;
	}
}