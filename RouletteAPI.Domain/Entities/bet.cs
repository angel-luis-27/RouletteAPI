using System;

namespace RouletteAPI.Domain.Entities
{
    public class Bet
    {
        public Guid Id { get; private set; }
        public Guid RouletteId { get; private set; }
        public Guid UserId { get; private set; }
        public string BetType { get; private set; }
        public int? Number { get; private set; }
        public string Color { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime PlacedAt { get; private set; }
        public string Result { get; private set; }
        public decimal WinningAmount { get; private set; }

        public Bet(Guid rouletteId, Guid userId, int number, decimal amount)
        {
            if (number < 0 || number > 36)
                throw new ArgumentException("El número debe estar entre 0 y 36");

            if (amount <= 0 || amount > 10000)
                throw new ArgumentException("El monto debe estar entre 1 y 10000 dólares");

            Id = Guid.NewGuid();
            RouletteId = rouletteId;
            UserId = userId;
            BetType = "number";
            Number = number;
            Amount = amount;
            PlacedAt = DateTime.UtcNow;
        }

        public Bet(Guid rouletteId, Guid userId, string color, decimal amount)
        {
            if (color.ToLower() != "red" && color.ToLower() != "black")
                throw new ArgumentException("El color debe ser red o black");

            if (amount <= 0 || amount > 10000)
                throw new ArgumentException("El monto debe estar entre 1 y 10000 dólares");

            Id = Guid.NewGuid();
            RouletteId = rouletteId;
            UserId = userId;
            BetType = "color";
            Color = color;
            Amount = amount;
            PlacedAt = DateTime.UtcNow;
        }

        public void Resolve(int winningNumber)
        {
            string winningColor = GetColorFromNumber(winningNumber);
            bool isWinner = false;
            decimal multiplier = 0;

            if (BetType == "number" && Number == winningNumber)
            {
                isWinner = true;
                multiplier = 5;
            }
            else if (BetType == "color" && Color.ToLower() == winningColor.ToLower())
            {
                isWinner = true;
                multiplier = 1.8m;
            }

            if (isWinner)
            {
                Result = "win";
                WinningAmount = Amount * multiplier;
            }
            else
            {
                Result = "loss";
                WinningAmount = 0;
            }
        }

        private string GetColorFromNumber(int number)
        {
            if (number == 0) return "red";
            return number % 2 == 0 ? "red" : "black";
        }
    }
}