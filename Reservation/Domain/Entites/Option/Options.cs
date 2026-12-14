using Microsoft.Identity.Client;
using Reservation.Domain.Entites.Order;
using System.Globalization;

namespace Reservation.Domain.Entites.Option
{
    public class Options
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public decimal UnitPrice { get; private set; }
        public bool IsActive { get; private set; } = true;
        public ICollection<OrderItems> OrderItems { get; private set; } = new List<OrderItems>();
        public bool IsDeleted { get; private set; }

        private Options() { }
        public Options(string name, decimal unitPrice, string? description = null)
        {
            if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice));
            SetName(name);
            SetUnitPrice(unitPrice);
            SetDescription(description);
            Active();
            
        }
         void SetName(string name)
        {
            if(String.IsNullOrEmpty(name))
                throw new ArgumentNullException(" نام امکانات نمیتواند خالی باشد");
            Name = name;

        }
        void SetDescription(string description)
        {
            if(String.IsNullOrEmpty(description))
                throw new ArgumentNullException(" توضیحات نمیتواند خالی باشد");
            Description = description;
        }
        void SetUnitPrice(decimal Price)
        {
            if(Price < 0)
                throw new ArgumentOutOfRangeException("مبلغ نمی تواند صفر باشد");
            UnitPrice = Price;

        }
        
        void IsDelete()
        {
            IsDeleted = true;
        }
        void Active()
        {
            IsActive = true;
        }
        void Deactive()
        {
            IsActive = false;
        }
        void Update(string name, decimal unitPrice, bool? IsActive, string? description = null )
        {
            SetName(name);
            SetUnitPrice(unitPrice);
            SetDescription(description);
            if (IsActive == true)
                Active();
            else
                Deactive();

        }
    }
}