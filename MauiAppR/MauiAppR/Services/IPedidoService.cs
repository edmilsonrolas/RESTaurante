using MauiAppR.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppR.Services
{
    public interface IPedidoService
    {
        Task<PedidoReadDto> CreateAsync(PedidoCreateDto dto);
    }
}
