using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RouletteAPI.Application.Interfaces;
using RouletteAPI.Domain.Entities;

namespace RouletteAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RouletteController : ControllerBase
    {
        private readonly IRouletteRepository _rouletteRepository;
        private readonly IBetRepository _betRepository;
        private readonly ILogger<RouletteController> _logger;

        public RouletteController(
            IRouletteRepository rouletteRepository,
            IBetRepository betRepository,
            ILogger<RouletteController> logger)
        {
            _rouletteRepository = rouletteRepository;
            _betRepository = betRepository;
            _logger = logger;
        }

        [HttpPost("create")]
        public async Task<ActionResult<Guid>> CreateRoulette()
        {
            var roulette = new Roulette();
            await _rouletteRepository.CreateAsync(roulette);
            _logger.LogInformation("Ruleta creada: {Id}", roulette.Id);
            return Ok(roulette.Id);
        }

        [HttpPut("open/{id}")]
        public async Task<ActionResult> OpenRoulette(Guid id)
        {
            var roulette = await _rouletteRepository.GetByIdAsync(id);
            if (roulette == null)
                return NotFound(new { message = "Ruleta no encontrada" });

            try
            {
                roulette.Open();
                await _rouletteRepository.UpdateAsync(roulette);
                return Ok(new { success = true, message = "Ruleta abierta" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("bet/{rouletteId}")]
        public async Task<ActionResult> PlaceBet(
            Guid rouletteId,
            [FromBody] BetRequest request,
            [FromHeader(Name = "X-User-Id")] Guid userId)
        {
            if (userId == Guid.Empty)
                return BadRequest(new { message = "Header X-User-Id requerido" });

            var roulette = await _rouletteRepository.GetByIdAsync(rouletteId);
            if (roulette == null)
                return NotFound(new { message = "Ruleta no encontrada" });

            if (!roulette.IsOpen())
                return BadRequest(new { message = "La ruleta está cerrada" });

            try
            {
                Bet bet = null;

                if (request.Number.HasValue)
                {
                    bet = new Bet(rouletteId, userId, request.Number.Value, request.Amount);
                }
                else if (!string.IsNullOrEmpty(request.Color))
                {
                    bet = new Bet(rouletteId, userId, request.Color, request.Amount);
                }
                else
                {
                    return BadRequest(new { message = "Debe apostar a un número o un color" });
                }

                await _betRepository.AddBetAsync(bet);
                return Ok(new { success = true, message = "Apuesta realizada" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("close/{rouletteId}")]
        public async Task<ActionResult> CloseRoulette(Guid rouletteId)
        {
            var roulette = await _rouletteRepository.GetByIdAsync(rouletteId);
            if (roulette == null)
                return NotFound(new { message = "Ruleta no encontrada" });

            if (!roulette.IsOpen())
                return BadRequest(new { message = "La ruleta ya está cerrada" });

            var bets = await _betRepository.GetBetsByRouletteIdAsync(rouletteId);
            if (bets == null || bets.Count == 0)
                return BadRequest(new { message = "No hay apuestas" });

            var random = new Random();
            int winningNumber = random.Next(0, 37);
            string winningColor = winningNumber == 0 ? "red" : (winningNumber % 2 == 0 ? "red" : "black");

            var result = new CloseRouletteResponse();
            result.WinningNumber = winningNumber;
            result.WinningColor = winningColor;
            result.UserResults = new List<UserBetResult>();

            var userGroups = bets.GroupBy(b => b.UserId);

            foreach (var group in userGroups)
            {
                var userResult = new UserBetResult();
                userResult.UserId = group.Key;
                userResult.TotalWon = 0;
                userResult.Bets = new List<BetDetail>();

                foreach (var bet in group)
                {
                    bet.Resolve(winningNumber);

                    var betDetail = new BetDetail();
                    betDetail.Type = bet.BetType;
                    betDetail.Value = bet.Number.HasValue ? bet.Number.Value.ToString() : bet.Color;
                    betDetail.Amount = bet.Amount;
                    betDetail.Result = bet.Result;
                    betDetail.WinningAmount = bet.WinningAmount;

                    userResult.Bets.Add(betDetail);
                    userResult.TotalWon += bet.WinningAmount;
                }

                result.UserResults.Add(userResult);
            }

            roulette.Close();
            await _rouletteRepository.UpdateAsync(roulette);

            return Ok(result);
        }

        [HttpGet("list")]
        public async Task<ActionResult<List<RouletteResponse>>> ListRoulettes()
        {
            var roulettes = await _rouletteRepository.GetAllAsync();
            var response = new List<RouletteResponse>();

            foreach (var r in roulettes)
            {
                var item = new RouletteResponse();
                item.Id = r.Id;
                item.State = r.State;
                item.CreatedAt = r.CreatedAt;
                item.OpenedAt = r.OpenedAt;
                response.Add(item);
            }

            return Ok(response);
        }
    }

    public class BetRequest
    {
        public int? Number { get; set; }
        public string Color { get; set; }
        public decimal Amount { get; set; }
    }

    public class CloseRouletteResponse
    {
        public int WinningNumber { get; set; }
        public string WinningColor { get; set; }
        public List<UserBetResult> UserResults { get; set; }
    }

    public class UserBetResult
    {
        public Guid UserId { get; set; }
        public decimal TotalWon { get; set; }
        public List<BetDetail> Bets { get; set; }
    }

    public class BetDetail
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public decimal Amount { get; set; }
        public string Result { get; set; }
        public decimal WinningAmount { get; set; }
    }

    public class RouletteResponse
    {
        public Guid Id { get; set; }
        public string State { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? OpenedAt { get; set; }
    }
}