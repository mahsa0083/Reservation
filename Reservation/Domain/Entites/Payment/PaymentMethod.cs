using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Reservation.Domain.Entites.Payment
{
    public enum PaymentMethod
    {
        [Display(Name = "Cash")]
        [Description("نقدی")]
        Cash = 1,

        [Display(Name = "Card")]
        [Description("کارت بانکی")]
        Card = 2,

        [Display(Name = "Online")]
        [Description("پرداخت اینترنتی")]
        Online = 3,

        [Display(Name = "BankTransfer")]
        [Description("واریز بانکی")]
        BankTransfer = 4
    }
}
