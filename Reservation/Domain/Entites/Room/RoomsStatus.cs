using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Reservation.Domain.Entites.Room
{
    public enum  RoomsStatus
    {
        [Display(Name = "Available")]
        [Description("آماده و قابل رزرو")]
        Available = 1,

        [Display(Name = "Reserved")]
        [Description("رزرو شده")]
        Reserved = 2,

        [Display(Name = "Occupied")]
        [Description("دارای مهمان")]
        Occupied = 3,

        [Display(Name = "Cleaning")]
        [Description("در حال نظافت")]
        Cleaning = 4,

        [Display(Name = "Maintenance")]
        [Description("در حال تعمیر و نگهداری")]
        Maintenance = 5,

        [Display(Name = "OutOfService")]
        [Description("خارج از سرویس")]
        OutOfService = 6
    }
}
