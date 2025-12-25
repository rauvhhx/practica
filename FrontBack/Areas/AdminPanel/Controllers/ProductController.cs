using FrontBack.Areas.AdminPanel.ViewModels;
using FrontBack.DAL;
using FrontBack.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FrontBack.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        public async Task< IActionResult> Index()
        {
            IEnumerable<GetProductVM> products = await _context.Products.Include(m=>m.Category).Include(i =>i.ProductImages).Select(s=> new GetProductVM
            {
                Id = s.Id,
                Name = s.Name,
                CategoryName=s.Category.Name,
                Image=s.ProductImages.FirstOrDefault(m=>m.IsPrimary ==true).ImageUrl,
                Price=s.Price,

            }).ToListAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            CreateProductVM createProductVM = new CreateProductVM()
            {
                Categories = await _context.Categories.ToListAsync(),
            };
            return View(createProductVM);
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM createProductVM)
        {
            if (!ModelState.IsValid)
            {
                createProductVM.Categories = await _context.Categories.ToListAsync();
                return View(createProductVM);
            }

            Product newProduct = new Product
            {
                Name = createProductVM.Name,
                Price = createProductVM.Price,
                Description = createProductVM.Description,
                SKU = createProductVM.SKU,
                CategoryId = createProductVM.CategoryId 
            };

            _context.Products.Add(newProduct); 
            await _context.SaveChangesAsync(); 

            return RedirectToAction(nameof(Index)); 
        }

    }
}
