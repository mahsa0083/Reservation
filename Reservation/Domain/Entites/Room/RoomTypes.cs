namespace Reservation.Domain.Entites.Room
{
    public class RoomTypes
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public int Capacity { get; private set; }
        public decimal BasePrice { get; private set; }
        public ICollection<Rooms> Rooms { get; private set; } = new List<Rooms>();

        private RoomTypes() { }

        public RoomTypes(string name, int capacity, decimal basePrice, string? description = null)
        {
            SetName(name);
            SetCapacity(capacity);
            SetBasePrice(basePrice);
            SetDescription(description);
        }

        private void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("نام نوع اتاق نمی‌تواند خالی باشد.", nameof(name));

            Name = name.Trim();
        }

        private void SetCapacity(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "ظرفیت اتاق باید بزرگ‌تر از صفر باشد.");

            Capacity = capacity;
        }

        private void SetBasePrice(decimal basePrice)
        {
            if (basePrice < 0)
                throw new ArgumentOutOfRangeException(nameof(basePrice), "قیمت پایه نمی‌تواند منفی باشد.");

            BasePrice = basePrice;
        }

        private void SetDescription(string? description)
        {
            if (description?.Length > 500)
                throw new ArgumentOutOfRangeException(nameof(description), "توضیحات نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");

            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        }

        public void Update(string name, int capacity, decimal basePrice, string? description = null)
        {
            SetName(name);
            SetCapacity(capacity);
            SetBasePrice(basePrice);
            SetDescription(description);
        }
    }
}
