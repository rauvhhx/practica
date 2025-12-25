using FrontBack.DAL;
using FrontBack.Models;
using FrontBack.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FrontBack.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Slider> sliders = _context.Sliders.ToList();
           SliderText sliderText = _context.SliderTexts.FirstOrDefault();
            HomeVM homeVM = new HomeVM
            {
                Sliders = sliders.ToList(),
                SliderText = sliderText
            };
            return View(homeVM);
        }
    }
}
