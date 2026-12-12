using Reservation.Domain.Entites.Room;

namespace Reservation.Domain.Entites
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
            SetName(name); SetCapacity(capacity); SetBasePrice(basePrice); Description = description;
        }
        void SetName(string name) 
        {
            if(String.IsNullOrEmpty(name)) 
                throw new ArgumentNullException(" نام اتاق نمیتواند خالی باشد");
            else 
                Name = name;
        }
        void SetCapacity(int capacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(" ظرفیت نمی تواند صفر باشد");
            else
                Capacity=capacity;

        }
        void SetBasePrice(decimal basePrice)
        {
            if (basePrice <= 0) throw new ArgumentOutOfRangeException(" قیمت پایه نمیتواند صفر یا منفی باشد");
            else 
                BasePrice=basePrice;
        }
       
    }
}