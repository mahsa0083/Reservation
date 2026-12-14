using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Reservation.Domain.Entites.Payment
{
    public enum PaymentStatus
    {
        [Display(Name = "Pending")]
        [Description("در انتظار پرداخت")]
        Pending = 1,

        [Display(Name = "Completed")]
        [Description("پرداخت موفق")]
        Completed = 2,

        [Display(Name = "Failed")]
        [Description("پرداخت ناموفق")]
        Failed = 3,

        [Display(Name = "Refunded")]
        [Description("مبلغ مسترد شده")]
        Refunded = 4
    }
}
