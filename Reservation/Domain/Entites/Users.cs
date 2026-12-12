namespace Reservation.Domain.Entites
{
    public class Users
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Lastname { get; private set; } = string.Empty;
        public string NationalCode { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public bool IsActive { get; private set; }
        public bool IaDelete { get; private set;  }
        protected Users() { }

        protected Users(string name, string lastname, string nationalCode, string email, string phone)
        {
            Name = name;
            Lastname = lastname;
            NationalCode = nationalCode;
            Email = email;
            Phone = phone;
        }

        public void Updated(string name , string lastname , string nationalcode, string email, string phone , bool Isactive)
        {
            Name = name;
            Lastname= lastname;
            NationalCode= nationalcode;
            Email = email;
            Phone = phone;  
            IsActive=Isactive;
        }
        public void IsDeleted()
        {
            IsActive = false;
            IaDelete = false;
        }
    }
}