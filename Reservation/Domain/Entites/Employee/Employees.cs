using Reservation.Domain.Entites.Order;
using Reservation.Domain.Entites.User;

namespace Reservation.Domain.Entites.Employees
{
    public class Employees : Users
    {
        public string PersonnelCode { get; private set; } = string.Empty;
        public EducationTypes EducationType { get; private set; }
        public EmployeePositionTypes Position { get; private set; }
        public bool IsDelete { get; private set; }
        public ICollection<Reservations> RegisteredReservations { get; private set; } = new List<Reservations>();
        public ICollection<Orders> RegisteredOrders { get; private set; } = new List<Orders>();

        protected Employees() { }

        public Employees(string name, string lastname, string nationalCode, string email, string phone,
            string personnelCode, int educationType, int position)
            : base(name, lastname, nationalCode, email, phone)
        {
            SetPersonalCode(personnelCode);
            SetEducationTypes(educationType);
            SetEmployeePositionTypes(position);
        }

        private void SetPersonalCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("کد پرسنلی الزامی است.", nameof(code));

            PersonnelCode = code;
        }

        private void SetEducationTypes(int type)
        {
            if (!Enum.IsDefined(typeof(EducationTypes), type))
                throw new ArgumentOutOfRangeException(nameof(type), "نوع تحصیلات معتبر نیست.");

            EducationType = (EducationTypes)type;
        }

        private void SetEmployeePositionTypes(int type)
        {
            if (!Enum.IsDefined(typeof(EmployeePositionTypes), type))
                throw new ArgumentOutOfRangeException(nameof(type), "سمت کارمند معتبر نیست.");

            Position = (EmployeePositionTypes)type;
        }

        protected override void OnDeleted()
        {
            IsDelete = true;
            base.OnDeleted();
        }

        private void AddRegisteredReservations(Reservations value)
        {
            ArgumentNullException.ThrowIfNull(value);
            RegisteredReservations.Add(value);
        }

        private void AddRegisteredOrders(Orders value)
        {
            ArgumentNullException.ThrowIfNull(value);
            RegisteredOrders.Add(value);
        }

        public void Update(string name, string lastname, string nationalCode, string email, string phone,
            string personnelCode, int educationType, int position, bool isActive)
        {
            Updated(name, lastname, nationalCode, email, phone, isActive);
            SetPersonalCode(personnelCode);
            SetEducationTypes(educationType);
            SetEmployeePositionTypes(position);
        }
    }
}
