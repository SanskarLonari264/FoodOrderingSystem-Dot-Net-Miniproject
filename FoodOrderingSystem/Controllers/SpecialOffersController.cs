using FoodOrderingSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderingSystem.Controllers
{
    public class SpecialOffersController : Controller
    {
        private readonly FoodOrderingDbContext _context;

        public SpecialOffersController(FoodOrderingDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            DateTime now = DateTime.Now;

            var offers = _context.SpecialOffers
                .Where(x => x.IsActive &&
                            (x.StartDate == null || x.StartDate <= now) &&
                            (x.EndDate == null || x.EndDate >= now))
                .OrderByDescending(x => x.OfferId)
                .ToList();

            return View(offers);
        }
    }
}