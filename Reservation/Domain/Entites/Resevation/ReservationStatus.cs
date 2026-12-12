using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Reservation.Domain.Entites
{
    public enum ReservationStatus
    {
        [Display(Name = "Pending")]
        [Description("در انتظار تأیید")]
        Pending = 1,

        [Display(Name = "Confirmed")]
        [Description("تأیید شده")]
        Confirmed = 2,

        [Display(Name = "CheckedIn")]
        [Description("پذیرش و ورود انجام شده")]
        CheckedIn = 3,

        [Display(Name = "CheckedOut")]
        [Description("خروج ثبت شده")]
        CheckedOut = 4,

        [Display(Name = "Cancelled")]
        [Description("لغو شده")]
        Cancelled = 5,

        [Display(Name = "NoShow")]
        [Description("عدم مراجعه مهمان")]
        NoShow = 6
    }
}
