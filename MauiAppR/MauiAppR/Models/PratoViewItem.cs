using CommunityToolkit.Mvvm.ComponentModel;
using MauiAppR.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppR.Models;

public partial class PratoViewItem : ObservableObject
{
    public required PratoDto Prato { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MostrarAdicionar))]
    [NotifyPropertyChangedFor(nameof(MostrarControles))]
    int quantidade;

    public bool MostrarAdicionar => Quantidade == 0;
    public bool MostrarControles => Quantidade > 0;
}
