using MauiAppR.Dtos;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace MauiAppR.Services
{
    public class PratoApiService : IPratoService
    {
        private readonly HttpClient _http;
        public PratoApiService(HttpClient http)
        {
            _http = http;
        }
        public async Task<List<PratoDto>> GetAllAsync()
        {
            Console.WriteLine("ainda nao chamou o endpoint");
            var response = await _http.GetAsync("api/pratos");
            Console.WriteLine("chamou o endpoint");
            if (response.IsSuccessStatusCode)
            {
                var pratos = await response.Content.ReadFromJsonAsync<List<PratoDto>>();
                return pratos ?? new List<PratoDto>();
            }

            throw new Exception("Erro ao chamar API");
        }
    }
}
