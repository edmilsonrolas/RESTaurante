using System;

namespace BlazorApp.Models;

public class PratoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Categoria { get; set; }
    public bool Disponivel { get; set; }
}
