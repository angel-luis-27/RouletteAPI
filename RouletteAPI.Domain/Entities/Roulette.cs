using System;

namespace RouletteAPI.Domain.Entities
{
    public class Roulette
    {
        public Guid Id { get; private set; }
        public string State { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? OpenedAt { get; private set; }

        public Roulette()
        {
            Id = Guid.NewGuid();
            State = "closed";
            CreatedAt = DateTime.UtcNow;
        }

        public void Open()
        {
            if (State == "open")
                throw new InvalidOperationException("La ruleta ya está abierta");

            State = "open";
            OpenedAt = DateTime.UtcNow;
        }

        public void Close()
        {
            if (State == "closed")
                throw new InvalidOperationException("La ruleta ya está cerrada");

            State = "closed";
        }

        public bool IsOpen()
        {
            return State == "open";
        }
    }
}