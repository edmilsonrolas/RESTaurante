using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppR.Models;

public partial class CarrinhoItem : ObservableObject
{
    public int PratoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Categoria { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Subtotal))]
    private int quantidade;

    public decimal Subtotal => Preco * Quantidade;
}
