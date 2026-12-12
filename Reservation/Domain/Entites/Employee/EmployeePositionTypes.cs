using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Reservation.Domain.Entites.Employees
{
    public enum EmployeePositionTypes
    {
        [Display(Name = "HotelManager")]
        [Description("مدیر هتل")]
        HotelManager = 1,

        [Display(Name = "DeputyManager")]
        [Description("معاون مدیر")]
        DeputyManager = 2,

        [Display(Name = "ReceptionManager")]
        [Description("مدیر پذیرش")]
        ReceptionManager = 3,

        [Display(Name = "Receptionist")]
        [Description("مسئول پذیرش")]
        Receptionist = 4,

        [Display(Name = "ReservationManager")]
        [Description("مدیر رزرواسیون")]
        ReservationManager = 5,

        [Display(Name = "Accountant")]
        [Description("حسابدار")]
        Accountant = 6,

        [Display(Name = "HousekeepingManager")]
        [Description("مدیر خانه‌داری")]
        HousekeepingManager = 7,

        [Display(Name = "Housekeeper")]
        [Description("نیروی خدمات و نظافت")]
        Housekeeper = 8,

        [Display(Name = "SecurityGuard")]
        [Description("نگهبان")]
        SecurityGuard = 9
    }
}
