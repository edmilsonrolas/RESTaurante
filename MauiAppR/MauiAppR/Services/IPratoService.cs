using MauiAppR.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppR.Services
{
    public interface IPratoService
    {
        Task<List<PratoDto>> GetAllAsync();
    }
}
