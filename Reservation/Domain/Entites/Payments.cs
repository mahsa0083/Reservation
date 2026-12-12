namespace Reservation.Domain.Entites
{
    public class Payments
    {
        public int Id { get; private set; }
        public int ReservationId { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime PaidAt { get; private set; } = DateTime.UtcNow;
        public PaymentMethod Method { get; private set; }
        public PaymentStatus Status { get; private set; } = PaymentStatus.Completed;
        public string? TrackingCode { get; private set; }
        public Reservations Reservation { get; private set; } = null!;

        private Payments() { }

        public Payments(int reservationId, decimal amount, PaymentMethod method, string? trackingCode = null)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            ReservationId = reservationId;
            Amount = amount;
            Method = method;
            TrackingCode = trackingCode;
        }
    }
}
