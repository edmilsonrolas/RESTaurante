using MauiAppR.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace MauiAppR.Services
{
    internal class PedidoApiService : IPedidoService
    {
        private readonly HttpClient _http;
        public PedidoApiService(HttpClient http)
        {
            _http = http;
        }
        public async Task<PedidoReadDto?> CreateAsync(PedidoCreateDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/pedidos", dto);
            response.EnsureSuccessStatusCode(); // Se o status não for 2xx, lança uma HttpRequestException

            return await response.Content.ReadFromJsonAsync<PedidoReadDto>();
        }
    }
}
