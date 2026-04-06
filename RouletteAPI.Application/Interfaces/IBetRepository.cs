using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RouletteAPI.Domain.Entities;

namespace RouletteAPI.Application.Interfaces
{
    public interface IBetRepository
    {
        Task AddBetAsync(Bet bet);
        Task<List<Bet>> GetBetsByRouletteIdAsync(Guid rouletteId);
    }
}