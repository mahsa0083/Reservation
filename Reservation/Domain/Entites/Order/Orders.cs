namespace Reservation.Domain.Entites.Order
{
    public class Orders
    {
        public int Id { get; private set; }
        public int ReservationId { get; private set; }
        public int? EmployeeId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public OrderStatus Status { get; private set; } = OrderStatus.Registered;
        public decimal TotalAmount { get; private set; }
        public Reservations Reservation { get; private set; } = null!;
        public Employees.Employees? Employee { get; private set; }
        public ICollection<OrderItems> Items { get; private set; } = new List<OrderItems>();

        private Orders() { }

        public Orders(int reservationId, decimal totalAmount, OrderStatus status = OrderStatus.Registered, int? employeeId = null)
        {
            SetReservationId(reservationId);
            SetTotalAmount(totalAmount);
            SetEmployeeId(employeeId);
            SetStatus(status);
        }

        private void SetReservationId(int reservationId)
        {
            if (reservationId <= 0)
                throw new ArgumentOutOfRangeException(nameof(reservationId), "شناسه رزرو باید بزرگ‌تر از صفر باشد.");

            ReservationId = reservationId;
        }

        private void SetEmployeeId(int? employeeId)
        {
            if (employeeId.HasValue && employeeId.Value <= 0)
                throw new ArgumentOutOfRangeException(nameof(employeeId), "شناسه کارمند باید بزرگ‌تر از صفر باشد.");

            EmployeeId = employeeId;
        }

        private void SetTotalAmount(decimal totalAmount)
        {
            if (totalAmount < 0)
                throw new ArgumentOutOfRangeException(nameof(totalAmount), "مبلغ سفارش نمی‌تواند منفی باشد.");

            TotalAmount = totalAmount;
        }

        private void SetStatus(OrderStatus status)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), status))
                throw new ArgumentOutOfRangeException(nameof(status), "وضعیت سفارش معتبر نیست.");

            Status = status;
        }

        public void MarkAsDelivered()
        {
            if (Status != OrderStatus.Registered)
                throw new InvalidOperationException("فقط سفارش ثبت‌شده قابل تحویل است.");

            Status = OrderStatus.Delivered;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Delivered)
                throw new InvalidOperationException("سفارش تحویل‌شده قابل لغو نیست.");

            if (Status == OrderStatus.Cancelled)
                throw new InvalidOperationException("سفارش قبلاً لغو شده است.");

            Status = OrderStatus.Cancelled;
        }

        public void Update(int reservationId, decimal totalAmount, int? employeeId = null)
        {
            if (Status != OrderStatus.Registered)
                throw new InvalidOperationException("فقط سفارش ثبت‌شده قابل ویرایش است.");

            SetReservationId(reservationId);
            SetTotalAmount(totalAmount);
            SetEmployeeId(employeeId);
        }

        public void RecalculateTotalAmount(decimal totalAmount)
        {
            if (Status != OrderStatus.Registered)
                throw new InvalidOperationException("مبلغ فقط برای سفارش ثبت‌شده قابل تغییر است.");

            SetTotalAmount(totalAmount);
        }
    }
}
