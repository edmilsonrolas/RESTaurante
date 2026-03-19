using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAppR.Dtos;
using MauiAppR.Models;
using MauiAppR.Services;
using System.Collections.ObjectModel;

namespace MauiAppR.ViewModel
{
    public partial class PratosViewModel : ObservableObject
    {
        private readonly IPratoService _service;
        private readonly CarrinhoViewModel _carrinho;

        public PratosViewModel(IPratoService service, CarrinhoViewModel carrinho)
        {
            _service = service;
            _carrinho = carrinho;

            Pratos = new ObservableCollection<PratoViewItem>();

            _carrinho.CarrinhoActualizado += ActualizarQuantidades;
        }

        [ObservableProperty]
        ObservableCollection<PratoViewItem> pratos = new();

        public async Task InitializeAsync()
        {
            await LoadPratos();
        }

        void ActualizarQuantidades()
        {
            foreach (var item in Pratos)
            {
                item.Quantidade = _carrinho.GetQuantidade(item.Prato.Id);
            }
        }

        [RelayCommand]
        async Task LoadPratos()
        {
            Pratos.Clear();
            var pratosApi = await _service.GetAllAsync();

            foreach (var prato in pratosApi)
            {
                Pratos.Add(new PratoViewItem
                {
                    Prato = prato,
                    Quantidade = _carrinho.GetQuantidade(prato.Id)
                });
            }
        }

        [RelayCommand]
        void AddPratoToCarrinho(PratoDto prato)
        {
            _carrinho.AddPratoCommand.Execute(prato);
        }

        [RelayCommand]
        void RemovePratoFromCarrinho(PratoDto prato)
        {
            _carrinho.RemovePratoCommand.Execute(prato);
        }

        [RelayCommand]
        async Task GoToCarrinho()
        {
            await Shell.Current.GoToAsync(nameof(CarrinhoPage));
        }

    }
}
