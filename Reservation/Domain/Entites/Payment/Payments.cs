using Reservation.Domain.Entites;

namespace Reservation.Domain.Entites.Payment
{
    public class Payments
    {
        public int Id { get; private set; }
        public int ReservationId { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime PaidAt { get; private set; } = DateTime.UtcNow;
        public PaymentMethod Method { get; private set; }
        public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
        public string? TrackingCode { get; private set; }
        public Reservations Reservation { get; private set; } = null!;

        private Payments() { }

        public Payments(int reservationId, decimal amount, PaymentMethod method, string? trackingCode = null)
        {
            SetReservationId(reservationId);
            SetAmount(amount);
            SetMethod(method);
            SetTrackingCode(trackingCode);
            Status = PaymentStatus.Pending;
        }

        private void SetReservationId(int reservationId)
        {
            if (reservationId <= 0)
                throw new ArgumentOutOfRangeException(nameof(reservationId), "شناسه رزرو باید بزرگ‌تر از صفر باشد.");

            ReservationId = reservationId;
        }

        private void SetAmount(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "مبلغ پرداخت باید بزرگ‌تر از صفر باشد.");

            Amount = amount;
        }

        private void SetMethod(PaymentMethod method)
        {
            if (!Enum.IsDefined(typeof(PaymentMethod), method))
                throw new ArgumentOutOfRangeException(nameof(method), "روش پرداخت معتبر نیست.");

            Method = method;
        }

        private void SetTrackingCode(string? trackingCode)
        {
            TrackingCode = string.IsNullOrWhiteSpace(trackingCode) ? null : trackingCode.Trim();
        }

        public void Complete(string? trackingCode = null)
        {
            if (Status != PaymentStatus.Pending)
                throw new InvalidOperationException("فقط پرداخت در انتظار را می‌توان تکمیل کرد.");

            SetTrackingCode(trackingCode);
            Status = PaymentStatus.Completed;
            PaidAt = DateTime.UtcNow;
        }

        public void Fail()
        {
            if (Status != PaymentStatus.Pending)
                throw new InvalidOperationException("فقط پرداخت در انتظار را می‌توان ناموفق ثبت کرد.");

            Status = PaymentStatus.Failed;
        }

        public void Refund()
        {
            if (Status != PaymentStatus.Completed)
                throw new InvalidOperationException("فقط پرداخت موفق قابل استرداد است.");

            Status = PaymentStatus.Refunded;
        }
    }
}
