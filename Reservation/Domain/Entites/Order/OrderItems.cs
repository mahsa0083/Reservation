using Reservation.Domain.Entites.Option;

namespace Reservation.Domain.Entites.Order
{
    public class OrderItems
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public int OptionId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public Orders Order { get; private set; } = null!;
        public Options Option { get; private set; } = null!;
        public bool IsDelete {get; set;}

        private OrderItems() { }
        public OrderItems(int orderId, int optionId, int quantity, decimal unitPrice)
        {
            SetQuantity(quantity);
            SetUnitPrice(unitPrice);
            SetQuantity(quantity);
            OptionId = optionId;
            OrderId = orderId;
            SetQuantity(quantity);
        }

        void IsDeleted()
        {
            IsDelete = true;
        }
        void SetQuantity(int quantity)
        {
             Quantity=quantity;
        }
        void IncreaseQuantity(int quantity)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(" مقدار نمی تواند 0 باشد");

            Quantity = Quantity+quantity;
            
            
        }
        void DecreaseQuantity(int quantity)
        {
            if(quantity >= 0)
                throw new ArgumentOutOfRangeException(" مقدار نمی تواند 0 باشد");
            if (quantity > Quantity)
                throw new ArgumentOutOfRangeException("مقدار کاهش درخواستی بیشتر از موجودی است");

            Quantity = Quantity-quantity;
        }
        void SetUnitPrice( decimal unitPrice)
        {
            if (UnitPrice <= 0)
                throw new ArgumentOutOfRangeException("مبلغ نمیتواند صفر باشد");
            UnitPrice = unitPrice;

        }
        void Update(int orderId, int optionId, int quantity, decimal unitPrice)
        {
            if (Quantity > 0)
            {
                IncreaseQuantity(quantity);

            }
            else if (quantity < 0)
            {
                DecreaseQuantity(quantity);
            }
            
            SetUnitPrice(unitPrice);
            OptionId = optionId;
            OrderId = orderId;
        }
    }
}