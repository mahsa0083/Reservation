namespace Reservation.Domain.Entites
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

        public Orders(int reservationId, decimal totalAmount, int? employeeId = null)
        {
            if (totalAmount < 0)
                throw new ArgumentOutOfRangeException(nameof(totalAmount));

            ReservationId = reservationId;
            TotalAmount = totalAmount;
            EmployeeId = employeeId;
        }
    }
}
