using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Reservation.Domain.Entites.Employees
{
    public enum EducationTypes
    {
        [Display(Name = "Illiterate")]
        [Description("بی‌سواد")]
        Illiterate = 1,

        [Display(Name = "Elementary")]
        [Description("مدرک تحصیلی ابتدایی")]
        Elementary = 2,

        [Display(Name = "Guidance")]
        [Description("مدرک تحصیلی دوره راهنمایی")]
        Guidance = 3,

        [Display(Name = "Diploma")]
        [Description("مدرک تحصیلی دیپلم")]
        Diploma = 4,

        [Display(Name = "AssociateDegree")]
        [Description("مدرک تحصیلی کاردانی")]
        AssociateDegree = 5,

        [Display(Name = "BachelorsDegree")]
        [Description("مدرک تحصیلی کارشناسی")]
        BachelorsDegree = 6,

        [Display(Name = "MastersDegree")]
        [Description("مدرک تحصیلی کارشناسی ارشد")]
        MastersDegree = 7,

        [Display(Name = "Doctorate")]
        [Description("مدرک تحصیلی دکتری")]
        Doctorate = 8,

        [Display(Name = "PostDoctorate")]
        [Description("مدرک تحصیلی پسادکتری")]
        PostDoctorate = 9
    }
}