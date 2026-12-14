using Reservation.Domain.Entites.Room;

namespace Reservation.Domain.Entites.Resevation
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
            SetReservationId(reservationId);
            SetRoomId(roomId);
            SetPricePerNight(pricePerNight);
        }

        private void SetReservationId(int reservationId)
        {
            if (reservationId <= 0)
                throw new ArgumentOutOfRangeException(nameof(reservationId), "شناسه رزرو باید بزرگ‌تر از صفر باشد.");

            ReservationId = reservationId;
        }

        private void SetRoomId(int roomId)
        {
            if (roomId <= 0)
                throw new ArgumentOutOfRangeException(nameof(roomId), "شناسه اتاق باید بزرگ‌تر از صفر باشد.");

            RoomId = roomId;
        }

        private void SetPricePerNight(decimal pricePerNight)
        {
            if (pricePerNight < 0)
                throw new ArgumentOutOfRangeException(nameof(pricePerNight), "قیمت هر شب نمی‌تواند منفی باشد.");

            PricePerNight = pricePerNight;
        }

        public void Update(int reservationId, int roomId, decimal pricePerNight)
        {
            SetReservationId(reservationId);
            SetRoomId(roomId);
            SetPricePerNight(pricePerNight);
        }

        public void ChangePrice(decimal pricePerNight)
        {
            SetPricePerNight(pricePerNight);
        }
    }
}
