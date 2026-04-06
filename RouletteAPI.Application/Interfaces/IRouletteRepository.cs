using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RouletteAPI.Domain.Entities;

namespace RouletteAPI.Application.Interfaces
{
    public interface IRouletteRepository
    {
        Task<Roulette> GetByIdAsync(Guid id);
        Task<List<Roulette>> GetAllAsync();
        Task CreateAsync(Roulette roulette);
        Task UpdateAsync(Roulette roulette);
    }
}