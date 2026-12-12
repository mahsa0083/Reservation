
using Reservation.Domain.Entites.Room;

namespace Reservation.Domain.Entites
{
    public class ReservationRooms
    {
        public int Id { get; private set; }
        public int ReservationId { get; private set; }
        public int RoomId { get; private set; }
        public decimal PricePerNight { get; private set; }
        public Reservations Reservation { get; private set; } = null!;
        public Rooms Room { get; private set; } = null!;


        private ReservationRooms() { }
        public ReservationRooms(int reservationId, int roomId, decimal pricePerNight)
        {
            if (pricePerNight < 0) throw new ArgumentOutOfRangeException(nameof(pricePerNight));
            ReservationId = reservationId; 
            RoomId = roomId; 
            PricePerNight = pricePerNight;
        }
    }
}