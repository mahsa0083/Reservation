using Reservation.Domain.Entites;
using Reservation.Domain.Entites.User;

namespace Reservation.Domain.Entites.Guest
{
    public class Guests : Users
    {
        public string? PassportNumber { get; private set; }
        public DateTime? BirthDate { get; private set; }
        public string? Nationality { get; private set; }
        public ICollection<Reservations> Reservations { get; private set; } = new List<Reservations>();

        protected Guests() { }

        public Guests(string name, string lastname, string nationalCode, string email, string phone,
            string? passportNumber = null, DateTime? birthDate = null, string? nationality = null)
            : base(name, lastname, nationalCode, email, phone)
        {
            PassportNumber = passportNumber;
            BirthDate = birthDate;
            Nationality = nationality;
        }

        void AddReservation (Reservations reservation)
        {
            Reservations.Add(reservation);
        }
        void update(string name, string lastname, string nationalCode, string email, string phone,
            string? passportNumber = null, DateTime? birthDate = null, string? nationality = null)
           
        {
            PassportNumber = passportNumber;
            BirthDate = birthDate;
            Nationality = nationality;
        }
    }
}