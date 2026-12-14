using Microsoft.Identity.Client;
using Reservation.Domain.Entites.Guest;
using Reservation.Domain.Entites.Order;
using Reservation.Domain.Entites.Payment;
using Reservation.Domain.Entites.Resevation;

namespace Reservation.Domain.Entites
{
    public class Reservations
    {
        public int Id { get; private set; }
        public string ReservationCode { get; private set; } = string.Empty;
        public int GuestId { get; private set; }
        public int? EmployeeId { get; private set; }
        public DateTime CheckInDate { get; private set; }
        public DateTime CheckOutDate { get; private set; }
        public int GuestCount { get; private set; }
        public ReservationStatus Status { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string? Notes { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public Guests Guest { get; private set; } = null!;
        public Employees.Employees? Employee { get; private set; }
        public ICollection<ReservationRooms> ReservationRooms { get; private set; } = new List<ReservationRooms>();
        public ICollection<Orders> Orders { get; private set; } = new List<Orders>();
        public ICollection<Payments> Payments { get; private set; } = new List<Payments>();

        private Reservations() { }

        public Reservations(string reservationCode, int guestId, DateTime checkInDate, DateTime checkOutDate,
            int guestCount, decimal totalAmount, int? employeeId = null, string? notes = null)
        {
            CheckDate(checkInDate , checkOutDate);
            CheckGuestCount(guestCount);
            CheckAmount(totalAmount);


             ReservationCode = reservationCode;
            GuestId = guestId;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
            GuestCount = guestCount;
            TotalAmount = totalAmount;
            EmployeeId = employeeId;
            Notes = notes;
            SetPendingStatus();
        }

        void CheckDate( DateTime dateIn , DateTime dateOut)
        {
            if(dateIn > dateOut)
                throw new ArgumentException(" تاریخ ورود نمیتواند بعد از تاریخ خروج باشد");
        }
        
        void CheckGuestCount( int guestCount )
        {
            if (guestCount <= 0)
                throw new ArgumentException("تعداد مهمانها نمی تواند صفر باشد ");
        }
        void CheckAmount(decimal Totalamount)
        {
            if (Totalamount <= 0)
                throw new ArgumentException(" مبلغ نمی تواند صفر باشد");
        }
        void SetPendingStatus()
        {
            Status= ReservationStatus.Pending;
        }
        void CheckCancellStatus(int status)
        {
            var item = (ReservationStatus)status;
            if (item == ReservationStatus.Cancelled)
                throw new ArgumentException("درخواست لغو قبلا فرستاده شده است");
        }

        void SetStatus(int status)
        {
            if((ReservationStatus)status==ReservationStatus.Cancelled)
                SetCanellStatus();
            else
                Status = (ReservationStatus)status;
        }

         void SetCanellStatus()
        {
            var remainingDays = CheckInDate.Date - DateTime.Now.Date;
            int days = remainingDays.Days;
            if(days >=7)
            {
                Status = ReservationStatus.Cancelled;
            }
            else if (days>=3 && days<7)
            {
                TotalAmount = TotalAmount * 20 / 100;
            }
            else if (days < 3)
            {
                TotalAmount = TotalAmount * 50 / 100;

            }
            else
            {
                throw new ArgumentOutOfRangeException(" لغو امکان پذیر نیست ");

            }
        }


        void SetReservationCode( string  code)
        {
            if (String.IsNullOrEmpty(code))
                throw new ArgumentNullException(" کد رزور نمیتواند خالی باشد ");
            ReservationCode = code;

        }
        void Update(string reservationCode, int guestId, DateTime checkInDate, DateTime checkOutDate,
         int guestCount, decimal totalAmount, int status, int? employeeId = null, string? notes = null )
        {
            CheckDate(checkInDate, checkOutDate);
            CheckGuestCount(guestCount);
            CheckAmount(totalAmount);


            SetReservationCode(reservationCode);
            GuestId = guestId;
            CheckDate(checkInDate,checkOutDate);
            CheckGuestCount( guestCount);
            CheckAmount(totalAmount);
            EmployeeId = employeeId;
            Notes = notes;
            SetStatus(status);
        }

        void AddGuest( Guests value )
        {
            Guest = value;
        }
        void AddEmployee(Employees.Employees values)
        {
            Employee= values;
        }
        void AddReservationRooms(ReservationRooms values)
        {
            ReservationRooms.Add(values);
        }
        void AddOrders(Orders values)
        {
            Orders.Add(values);
        }
        void AddPayments(Payments values)
        {
            Payments.Add(values);
        }
        
    }
}
