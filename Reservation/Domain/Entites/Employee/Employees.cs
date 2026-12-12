namespace Reservation.Domain.Entites.Employees
{
    public class Employees : Users
    {
        public string PersonnelCode { get; private set; } = string.Empty;
        public EducationTypes EducationType { get; private set; }
        public EmployeePositionTypes Position { get; private set; }
        public bool IsActive { get; private set; } = true;
        public bool IsDelete { get; private set; } 
        public ICollection<Reservations> RegisteredReservations { get; private set; } = new List<Reservations>();
        public ICollection<Orders> RegisteredOrders { get; private set; } = new List<Orders>();

        protected Employees() { }

        public Employees(string name, string lastname, string nationalCode, string email, string phone,
            string personnelCode, int educationType, int position )
            : base(name, lastname, nationalCode, email, phone)
        {
            SetPersonalCode(personnelCode);
            SetEducationTypes(educationType);
            SetEmployeePositionTypes(position);
            SetActive();
            IsDeleted();
            
        }

        void SetPersonalCode( string code)
        {
            if (String.IsNullOrEmpty(code))
                throw new ArgumentNullException(" òœ Å—”‰·? ‰„?  Ê«‰œ Œ«·? »«‘œ");
            else
                PersonnelCode = code;
        }
        void SetEducationTypes(int type)
        {
            EducationType = (EducationTypes)type;
        }
        void SetEmployeePositionTypes (int type)
        {
            Position = (EmployeePositionTypes)type;
        }
        void SetActive()
        {
            IsActive = true;
        }
        void SetDeactive()
        {
            IsActive = false;
        }
        void IsDeleted()
        {
            IsDelete = false;
        }
        void AddRegisteredReservations(Reservations value)
        {
            RegisteredReservations.Add(value);
        }
        void AddRegisteredOrders(Orders value)
        {
            RegisteredOrders.Add(value);
        }

        void Update(string name, string lastname, string nationalCode, string email, string phone,
             string personnelCode, int educationType, int position , bool IsAtive  )
           
        {
            SetPersonalCode(personnelCode);
            SetEducationTypes(educationType);
            SetEmployeePositionTypes(position);

            if (IsAtive == true)
                SetActive();
            else
                SetDeactive();

        }
    }
}
