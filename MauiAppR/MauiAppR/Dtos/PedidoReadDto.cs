using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppR.Dtos
{
    public class PedidoReadDto
    {
        public int PedidoId { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public DateTime DataPedido { get; set; }
        public int Estado { get; set; }
        public List<PedidoPratoReadDto> Pratos { get; set; } = new();
        public decimal ValorTotal { get; set; }
    }

    public class PedidoPratoReadDto
    {
        public int PratoId { get; set; }
        public string PratoNome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}

