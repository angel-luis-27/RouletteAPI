using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using RouletteAPI.Application.Interfaces;
using RouletteAPI.Domain.Entities;

namespace RouletteAPI.Infrastructure.Repositories
{
    public class RedisRouletteRepository : IRouletteRepository
    {
        private readonly IDistributedCache _cache;
        private const string RouletteKeyPrefix = "roulette:";
        private const string RoulettesListKey = "roulettes:all";

        public RedisRouletteRepository(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task CreateAsync(Roulette roulette)
        {
            var serialized = JsonSerializer.Serialize(roulette);
            await _cache.SetStringAsync($"{RouletteKeyPrefix}{roulette.Id}", serialized);

            var roulettesList = await GetRoulettesListAsync();
            roulettesList.Add(roulette.Id);
            await SaveRoulettesListAsync(roulettesList);
        }

        public async Task<Roulette> GetByIdAsync(Guid id)
        {
            var serialized = await _cache.GetStringAsync($"{RouletteKeyPrefix}{id}");
            return serialized == null ? null : JsonSerializer.Deserialize<Roulette>(serialized);
        }

        public async Task<List<Roulette>> GetAllAsync()
        {
            var roulettes = new List<Roulette>();
            var roulettesList = await GetRoulettesListAsync();

            foreach (var id in roulettesList)
            {
                var roulette = await GetByIdAsync(id);
                if (roulette != null) roulettes.Add(roulette);
            }
            return roulettes;
        }

        public async Task UpdateAsync(Roulette roulette)
        {
            var serialized = JsonSerializer.Serialize(roulette);
            await _cache.SetStringAsync($"{RouletteKeyPrefix}{roulette.Id}", serialized);
        }

        private async Task<List<Guid>> GetRoulettesListAsync()
        {
            var serialized = await _cache.GetStringAsync(RoulettesListKey);
            return serialized == null ? new List<Guid>() : JsonSerializer.Deserialize<List<Guid>>(serialized);
        }

        private async Task SaveRoulettesListAsync(List<Guid> roulettes)
        {
            var serialized = JsonSerializer.Serialize(roulettes);
            await _cache.SetStringAsync(RoulettesListKey, serialized);
        }
    }
}