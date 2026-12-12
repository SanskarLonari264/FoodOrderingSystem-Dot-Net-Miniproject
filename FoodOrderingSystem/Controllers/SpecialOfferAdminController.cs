using FoodOrderingSystem.Data;
using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderingSystem.Controllers
{
    public class SpecialOfferAdminController : Controller
    {
        private readonly FoodOrderingDbContext _context;

        public SpecialOfferAdminController(FoodOrderingDbContext context)
        {
            _context = context;
        }

        // =========================
        // CHECK ADMIN
        // =========================

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Username") == "admin";
        }

        // =========================
        // VIEW OFFERS
        // =========================

        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var offers = _context.SpecialOffers
                .OrderByDescending(x => x.OfferId)
                .ToList();

            return View(offers);
        }

        // =========================
        // CREATE OFFER
        // =========================

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SpecialOffer offer)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(offer);
            }

            _context.SpecialOffers.Add(offer);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // EDIT OFFER
        // =========================

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var offer = _context.SpecialOffers
                .FirstOrDefault(x => x.OfferId == id);

            if (offer == null)
            {
                return NotFound();
            }

            return View(offer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SpecialOffer offer)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View(offer);
            }

            _context.SpecialOffers.Update(offer);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // =========================
        // DELETE / DEACTIVATE OFFER
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var offer = _context.SpecialOffers
                .FirstOrDefault(x => x.OfferId == id);

            if (offer == null)
            {
                return NotFound();
            }

            offer.IsActive = !offer.IsActive;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}