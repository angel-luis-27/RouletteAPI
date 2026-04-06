using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RouletteAPI.Application.Interfaces;
using RouletteAPI.Domain.Entities;

namespace RouletteAPI.Infrastructure.Repositories
{
    public class InMemoryRouletteRepository : IRouletteRepository
    {
        private static readonly Dictionary<Guid, Roulette> _roulettes = new Dictionary<Guid, Roulette>();

        public Task CreateAsync(Roulette roulette)
        {
            _roulettes[roulette.Id] = roulette;
            return Task.CompletedTask;
        }

        public Task<Roulette> GetByIdAsync(Guid id)
        {
            Roulette roulette = null;
            _roulettes.TryGetValue(id, out roulette);
            return Task.FromResult(roulette);
        }

        public Task<List<Roulette>> GetAllAsync()
        {
            return Task.FromResult(_roulettes.Values.ToList());
        }

        public Task UpdateAsync(Roulette roulette)
        {
            _roulettes[roulette.Id] = roulette;
            return Task.CompletedTask;
        }
    }
}