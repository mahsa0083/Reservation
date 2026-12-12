namespace Reservation.Domain.Entites
{
    public class Options
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public decimal UnitPrice { get; private set; }
        public bool IsActive { get; private set; } = true;
        public ICollection<OrderItems> OrderItems { get; private set; } = new List<OrderItems>();

        private Options() { }
        public Options(string name, decimal unitPrice, string? description = null)
        {
            if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
            Name = name; UnitPrice = unitPrice; Description = description;
        }
    }
}