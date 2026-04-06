using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RouletteAPI.Application.Interfaces;
using RouletteAPI.Domain.Entities;

namespace RouletteAPI.Infrastructure.Repositories
{
    public class InMemoryBetRepository : IBetRepository
    {
        private static readonly List<Bet> _bets = new List<Bet>();

        public Task AddBetAsync(Bet bet)
        {
            _bets.Add(bet);
            return Task.CompletedTask;
        }

        public Task<List<Bet>> GetBetsByRouletteIdAsync(Guid rouletteId)
        {
            var bets = _bets.Where(b => b.RouletteId == rouletteId).ToList();
            return Task.FromResult(bets);
        }
    }
}