namespace Reservation.Domain.Entites
{
    public class OrderItems
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public int OptionId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public Orders Order { get; private set; } = null!;
        public Options Option { get; private set; } = null!;

        private OrderItems() { }
        public OrderItems(int orderId, int optionId, int quantity, decimal unitPrice)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
            OrderId = orderId; OptionId = optionId; Quantity = quantity; UnitPrice = unitPrice;
        }
    }
}