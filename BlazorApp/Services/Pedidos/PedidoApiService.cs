using System;
using BlazorApp.Models;
using BlazorApp.Models.Pedidos;
using BlazorApp.Services.Pedidos;

namespace BlazorApp.Services;

public class PedidoApiService : IPedidoService
{
    private readonly HttpClient _http;
    public PedidoApiService(HttpClient http)
        => _http = http;

    public async Task CreateAsync(PedidoCreateDto novoPedido)
    {
        var response = await _http.PostAsJsonAsync("api/pedidos", novoPedido);
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<PedidoReadDto>> GetAllAsync()
    {
        var response = await _http.GetAsync("api/pedidos");

        if (response.IsSuccessStatusCode)
        {
            var pedidos = await response.Content.ReadFromJsonAsync<List<PedidoReadDto>>();
            return pedidos ?? [];
        }
        throw new Exception("Erro ao chamar API");
    }

    public async Task<PedidoReadDto?> GetByIdAsync(int id)
        => await _http.GetFromJsonAsync<PedidoReadDto>($"api/pedidos/{id}");

}
