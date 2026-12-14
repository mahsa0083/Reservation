using Reservation.Domain.Entites.Resevation;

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
            SetRoomNumber(roomNumber);
            SetFloor(floor);
            SetDescriptio( description);
            SetStatus();
            Active();
        }


        void SetDescriptio(string descriptio)
        {
            if (Description.Length <= 10)
                throw new ArgumentException("توضیحات نمیتواند کمتر از 10 کرکتر باشند");
            if (Description.Length > 300)
                throw new ArgumentException("توضیحات نمی تواند بیشتر از 300 کرکتر باشند ");
            if (String.IsNullOrEmpty(descriptio) || String.IsNullOrWhiteSpace(descriptio))
                throw new ArgumentException("توضیحات نمی تواند خالی باشند");

            Description = descriptio;   
        }
        void SetFloor(int floor)
        {
            if (floor <= 0)
            {
                Floor = floor;
            }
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

        
       void Active()
        {
            IsActive = true;
        }
        void Deactive()
        {
            IsActive=false;
        }

        void Update(int roomNumber, int floor, int roomTypeId, bool IsActive, string? description = null )
        {
            SetRoomNumber(roomNumber);
            SetFloor(floor);
            SetDescriptio(description);
            SetStatus();
            if (IsActive == false)
                Deactive();
            else
                Active();
        }

    }
}