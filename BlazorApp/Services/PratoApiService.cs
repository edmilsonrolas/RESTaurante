using System;
using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services;

public class PratoApiService : IPratoService
{
    private readonly HttpClient _http;
    public PratoApiService(HttpClient http)
        => _http = http;

    public async Task<List<PratoDto>> GetAllAsync()
    {
        var response = await _http.GetAsync("api/pratos");

        if (response.IsSuccessStatusCode)
        {
            var pratos = await response.Content.ReadFromJsonAsync<List<PratoDto>>();
            return pratos ?? [];
        }

        throw new Exception("Erro ao chamar API");
    }

    public async Task<PratoDto?> GetByIdAsync(int id)
        => await _http.GetFromJsonAsync<PratoDto>($"api/pratos/{id}");

    public async Task CreateAsync(PratoDto novoPrato)
    {
        var response = await _http.PostAsJsonAsync("api/pratos", novoPrato);
        response.EnsureSuccessStatusCode(); // Se o status não for 2xx, lança uma HttpRequestException
    }
    public async Task UpdateAsync(PratoDto pratoActualizado)
        => await _http.PutAsJsonAsync($"api/pratos/{pratoActualizado.Id}", pratoActualizado);

    public async Task DeleteAsync(int id)
        => await _http.DeleteAsync($"api/pratos/{id}");

}
