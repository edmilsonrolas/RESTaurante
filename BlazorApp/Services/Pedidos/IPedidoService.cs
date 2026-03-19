using System;
using BlazorApp.Models;
using BlazorApp.Models.Pedidos;

namespace BlazorApp.Services.Pedidos;

public interface IPedidoService
{
    Task<List<PedidoReadDto>> GetAllAsync();

    Task<PedidoReadDto?> GetByIdAsync(int id);

    Task CreateAsync(PedidoCreateDto pedido);

}
