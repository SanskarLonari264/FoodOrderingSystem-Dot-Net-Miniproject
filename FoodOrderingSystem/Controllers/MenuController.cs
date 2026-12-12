using FoodOrderingSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderingSystem.Controllers
{
    public class MenuController : Controller
    {
        private readonly FoodOrderingDbContext _context;

        public MenuController(FoodOrderingDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var menuItems = _context.MenuItems
                .Where(x => x.IsAvailable)
                .ToList();

            return View(menuItems);
        }
    }
}