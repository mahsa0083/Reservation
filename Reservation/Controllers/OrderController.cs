using Microsoft.AspNetCore.Mvc;

namespace Reservation.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
