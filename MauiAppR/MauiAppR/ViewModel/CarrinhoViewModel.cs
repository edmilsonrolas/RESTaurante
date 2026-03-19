using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiAppR.Dtos;
using MauiAppR.Models;
using MauiAppR.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MauiAppR.ViewModel;

public partial class CarrinhoViewModel : ObservableObject
{
    private readonly IPedidoService _pedidoService;
    public CarrinhoViewModel(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
        Items = new ObservableCollection<CarrinhoItem>();
    }

    [ObservableProperty]
    ObservableCollection<CarrinhoItem> items = new();

    public decimal Total
        => Items.Sum(i => i.Subtotal);

    partial void OnItemsChanged(ObservableCollection<CarrinhoItem> value)
        => OnPropertyChanged(nameof(Total));

    public int GetQuantidade(int pratoId)
    {
        var item = Items.FirstOrDefault(i => i.PratoId == pratoId);
        return item?.Quantidade ?? 0;
    }

    public event Action? CarrinhoActualizado;

    [RelayCommand]
    async Task AddPrato(PratoDto prato)
    {
        Console.WriteLine("chegou no add hoje");
        var existente = Items.FirstOrDefault(i => i.PratoId == prato.Id);

        if (existente != null)
        {
            AddPratoCarrinho(existente);
        }
        else
        {
            Items.Add(new CarrinhoItem
            {
                PratoId = prato.Id,
                Nome = prato.Nome,
                Preco = prato.Preco,
                Categoria = prato.Categoria,
                Quantidade = 1
            });
        }
        CarrinhoActualizado?.Invoke();
    }

    [RelayCommand]
    void AddPratoCarrinho(CarrinhoItem item)
    {
        item.Quantidade++;
        OnPropertyChanged(nameof(Total));
    }

    [RelayCommand]
    void RemovePratoCarrinho(CarrinhoItem item)
    {
        var prato = Items.FirstOrDefault(p => p.PratoId == item.PratoId);
        if (prato == null) return;

        if (prato.Quantidade > 1)
            prato.Quantidade--;
        else
            Items.Remove(prato);
        OnPropertyChanged(nameof(Total));
    }

    [RelayCommand]
    void RemovePrato(PratoDto prato)
    {
        var item = Items.FirstOrDefault(i => i.PratoId == prato.Id);
        if (item == null) return;

        if (item.Quantidade > 1)
            item.Quantidade--;
        else 
            Items.Remove(item);
        OnPropertyChanged(nameof(Total));

        CarrinhoActualizado?.Invoke();
    }

    [RelayCommand]
    async Task ConfirmPedido()
    {
        Console.WriteLine("chegou");
        if (!items.Any())
        {
            //Console.Write()
            await Shell.Current.DisplayAlertAsync(
                "Carrinho vazio",
                "Adiciona pratos antes de confirmar",
                "OK");
            return;
        }

        bool confirmar = await Shell.Current.DisplayAlertAsync(
            "Confirmar",
            "Enviar pedido?",
            "OK",
            "Cancelar");

        if (!confirmar) return;

        var dto = new PedidoCreateDto
        {
            ClienteId = 3,
            TrabalhadorId = 7,
            Pratos = Items.Select(i => new PratoQuantidadeDto
            {
                PratoId = i.PratoId,
                Quantidade = i.Quantidade
            }).ToList()
        };

        var pedidoCriado = await _pedidoService.CreateAsync(dto);
        Items.Clear();
        OnPropertyChanged(nameof(Total));

        await Shell.Current.DisplayAlertAsync(
            "Sucesso",
            $"Pedido criado com Id {pedidoCriado.PedidoId}",
            "OK");

        await Shell.Current.GoToAsync("..");
    }
}
