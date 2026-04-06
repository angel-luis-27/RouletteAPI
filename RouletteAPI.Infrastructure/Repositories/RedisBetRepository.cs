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
    public class RedisBetRepository : IBetRepository
    {
        private readonly IDistributedCache _cache;
        private const string BetsKeyPrefix = "bets:roulette:";

        public RedisBetRepository(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task AddBetAsync(Bet bet)
        {
            var key = $"{BetsKeyPrefix}{bet.RouletteId}";
            var bets = await GetBetsByRouletteIdAsync(bet.RouletteId);
            var betsList = bets.ToList();
            betsList.Add(bet);

            var serialized = JsonSerializer.Serialize(betsList);
            await _cache.SetStringAsync(key, serialized);
        }

        public async Task<List<Bet>> GetBetsByRouletteIdAsync(Guid rouletteId)
        {
            var key = $"{BetsKeyPrefix}{rouletteId}";
            var serialized = await _cache.GetStringAsync(key);

            return string.IsNullOrEmpty(serialized)
                ? new List<Bet>()
                : JsonSerializer.Deserialize<List<Bet>>(serialized);
        }
    }
}