using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Reservation.Domain.Entites.Order
{
    public enum OrderStatus
    {
        [Display(Name = "Registered")]
        [Description("ثبت شده")]
        Registered = 1,

        [Display(Name = "Delivered")]
        [Description("تحویل داده شده")]
        Delivered = 2,

        [Display(Name = "Cancelled")]
        [Description("لغو شده")]
        Cancelled = 3
    }
}
