namespace Reservation.Domain.Entites.Room
{
    public class Rooms
    {
        public int Id { get; private set; }
        public int RoomNumber { get; private set; } 
        public int Floor { get; private set; }
        public int RoomTypeId { get; private set; }
        public bool IsActive { get; private set; } = true;
        public string? Description { get; private set; }
        public RoomTypes RoomType { get; private set; } = null!;
        public ICollection<ReservationRooms> ReservationRooms { get; private set; } = new List<ReservationRooms>();
        public RoomsStatus Status { get; private set; } 

        private Rooms() { }
        public Rooms(int roomNumber, int floor, int roomTypeId, string? description = null)
        {
            RoomNumber = roomNumber; Floor = floor; RoomTypeId = roomTypeId; Description = description; SetStatus();
        }

        void SetRoomNumber(int roomNumber)
        {
            if (roomNumber == 0)
                throw new ArgumentException(" شماره اتاق نمیتواند صفر باشد");
            else
                RoomNumber = roomNumber;
        }
        void SetStatus()
        {
            if (IsActive == false)
                throw new InvalidOperationException("اتاق غیر فعال است ");
            else
                Status = RoomsStatus.Available;
               
        }

    }
}