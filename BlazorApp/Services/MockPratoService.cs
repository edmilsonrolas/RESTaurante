using System;
using BlazorApp.Components.Pages.Pratos;
using BlazorApp.Models;

namespace BlazorApp.Services;

public class MockPratoService : IPratoService
{
    private readonly List<PratoDto> _pratos =
    [
        new() {Id = 1, Nome = "Frango Grelhado", Descricao = "Frango grelhado com batata frita", Preco = 850, Categoria = 2, Disponivel = true},
        new() {Id = 2, Nome = "Arroz com Feijão", Descricao = "Arroz com Feijã", Preco = 650, Categoria = 2, Disponivel = true},
        new() {Id = 3, Nome = "Peixe Frito", Descricao = "Peixe fresco frito com arroz", Preco = 750, Categoria = 2, Disponivel = true}
    ];
    public Task CreateAsync(PratoDto prato)
    {
        prato.Id = _pratos.Max(p => p.Id) + 1;
        _pratos.Add(prato);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _pratos.RemoveAll(p => p.Id == id);
        return Task.CompletedTask;
    }

    public Task<List<PratoDto>> GetAllAsync()
        => Task.FromResult(_pratos.ToList());

    public Task<PratoDto?> GetByIdAsync(int id)
        => Task.FromResult(_pratos.FirstOrDefault(p => p.Id == id));

    public Task UpdateAsync(PratoDto dto)
    {
        var prato = _pratos.First(p => p.Id == dto.Id);
        prato.Nome = dto.Nome;
        prato.Descricao = dto.Descricao;
        prato.Preco = dto.Preco;
        prato.Categoria = dto.Categoria;
        return Task.CompletedTask;
    }

}
