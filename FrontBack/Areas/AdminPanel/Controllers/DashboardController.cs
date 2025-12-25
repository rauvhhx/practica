using FrontBack.DAL;
using Microsoft.AspNetCore.Mvc;

namespace FrontBack.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
