using FoodOrderingSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderingSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly FoodOrderingDbContext _context;

        public AdminController(FoodOrderingDbContext context)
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
        // ADMIN DASHBOARD
        // =========================

        public IActionResult Dashboard()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            // Total Orders
            int totalOrders = _context.Orders.Count();

            // Total Sales
            decimal totalSales = _context.Orders
                .Sum(x => (decimal?)x.TotalAmount) ?? 0;

            // Available Menu Items
            int availableMenuItems = _context.MenuItems
                .Count(x => x.IsAvailable);

            // Pending Orders
            int pendingOrders = _context.Orders
                .Count(x => x.Status == "Pending");

            // Confirmed Orders
            int confirmedOrders = _context.Orders
                .Count(x => x.Status == "Confirmed");

            // Preparing Orders
            int preparingOrders = _context.Orders
                .Count(x => x.Status == "Preparing");

            // Out for Delivery
            int outForDeliveryOrders = _context.Orders
                .Count(x => x.Status == "Out for Delivery");

            // Delivered Orders
            int deliveredOrders = _context.Orders
                .Count(x => x.Status == "Delivered");

            // Send data to View
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalSales = totalSales;
            ViewBag.AvailableMenuItems = availableMenuItems;

            ViewBag.PendingOrders = pendingOrders;
            ViewBag.ConfirmedOrders = confirmedOrders;
            ViewBag.PreparingOrders = preparingOrders;
            ViewBag.OutForDeliveryOrders = outForDeliveryOrders;
            ViewBag.DeliveredOrders = deliveredOrders;

            return View();
        }

        // =========================
        // ADMIN REPORTS
        // =========================

        public IActionResult Reports()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            // Total Orders
            int totalOrders = _context.Orders.Count();

            // Total Sales
            decimal totalSales = _context.Orders
                .Sum(x => (decimal?)x.TotalAmount) ?? 0;

            // Today's Date
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);

            // Today's Orders
            int todayOrders = _context.Orders
                .Count(x => x.OrderDate >= today &&
                            x.OrderDate < tomorrow);

            // Today's Sales
            decimal todaySales = _context.Orders
                .Where(x => x.OrderDate >= today &&
                            x.OrderDate < tomorrow)
                .Sum(x => (decimal?)x.TotalAmount) ?? 0;

            // Order Status Counts
            int pendingOrders = _context.Orders
                .Count(x => x.Status == "Pending");

            int confirmedOrders = _context.Orders
                .Count(x => x.Status == "Confirmed");

            int preparingOrders = _context.Orders
                .Count(x => x.Status == "Preparing");

            int outForDeliveryOrders = _context.Orders
                .Count(x => x.Status == "Out for Delivery");

            int deliveredOrders = _context.Orders
                .Count(x => x.Status == "Delivered");

            // Send data to Reports View
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalSales = totalSales;

            ViewBag.TodayOrders = todayOrders;
            ViewBag.TodaySales = todaySales;

            ViewBag.PendingOrders = pendingOrders;
            ViewBag.ConfirmedOrders = confirmedOrders;
            ViewBag.PreparingOrders = preparingOrders;
            ViewBag.OutForDeliveryOrders = outForDeliveryOrders;
            ViewBag.DeliveredOrders = deliveredOrders;

            return View();
        }

        // =========================
        // ADMIN ORDERS
        // =========================

        public IActionResult Orders()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = _context.Orders
                .OrderByDescending(x => x.OrderDate)
                .ToList();

            return View(orders);
        }

        // =========================
        // UPDATE ORDER STATUS
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var order = _context.Orders
                .FirstOrDefault(x => x.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;

            _context.SaveChanges();

            return RedirectToAction("Orders");
        }
    }
}