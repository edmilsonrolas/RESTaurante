using System;
using BlazorApp.Models;

namespace BlazorApp.Services;

public interface IPratoService
{
    Task<List<PratoDto>> GetAllAsync();
    Task<PratoDto?> GetByIdAsync(int id);
    Task CreateAsync(PratoDto pratoDto);
    Task UpdateAsync(PratoDto pratoDtodto);
    Task DeleteAsync(int id);
}
