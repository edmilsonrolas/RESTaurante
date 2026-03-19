using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace MauiAppR.Dtos
{
    public class PedidoCreateDto
    {
        public int ClienteId { get; set; }
        public int TrabalhadorId { get; set; }
        public List<PratoQuantidadeDto>? Pratos { get; set; }
    }

    public class PratoQuantidadeDto
    {
        public int PratoId { get; set; }
        public int Quantidade { get; set; }
    }
}
