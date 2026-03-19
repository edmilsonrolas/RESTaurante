using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Models;

public class PedidoCreateDto
{
    [Required]
    public int ClienteId { get; set; }
    public int TrabalhadorId { get; set; }

    [MinLength(1, ErrorMessage = "Adiciona pelo menos um prato")]
    public List<PratoQuantidadeDto> Pratos { get; set; } = new();
}

public class PratoQuantidadeDto
{
    public int PratoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que 0")]
    public int Quantidade { get; set; }
}