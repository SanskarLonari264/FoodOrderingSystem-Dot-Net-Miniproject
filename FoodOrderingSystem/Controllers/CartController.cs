using FoodOrderingSystem.Data;
using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FoodOrderingSystem.Controllers
{
    public class CartController : Controller
    {
        private readonly FoodOrderingDbContext _context;

        public CartController(FoodOrderingDbContext context)
        {
            _context = context;
        }

        // =========================
        // CART
        // =========================

        public IActionResult Index()
        {
            var cart = GetCart();

            return View(cart);
        }

        // =========================
        // ADD TO CART
        // =========================

        public IActionResult Add(int id)
        {
            var item = _context.MenuItems
                .FirstOrDefault(x => x.MenuItemId == id);

            if (item == null)
            {
                return NotFound();
            }

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(
                x => x.MenuItemId == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    MenuItemId = item.MenuItemId,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // =========================
        // INCREASE QUANTITY
        // =========================

        public IActionResult Increase(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(
                x => x.MenuItemId == id);

            if (item != null)
            {
                item.Quantity++;
                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        // =========================
        // DECREASE QUANTITY
        // =========================

        public IActionResult Decrease(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(
                x => x.MenuItemId == id);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }

                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        // =========================
        // CHECKOUT
        // =========================

        public IActionResult Checkout()
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            return View(cart);
        }

        // =========================
        // PLACE ORDER
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder()
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            var username =
                HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            // Calculate total

            decimal totalAmount =
                cart.Sum(x => x.Total);

            // =========================
            // CREATE ORDER
            // =========================

            var order = new Order
            {
                OrderDate = DateTime.Now,
                CustomerName = username,
                Status = "Pending",
                TotalAmount = totalAmount
            };

            _context.Orders.Add(order);

            _context.SaveChanges();

            // =========================
            // CREATE ORDER ITEMS
            // =========================

            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    Price = item.Price
                };

                _context.OrderItems.Add(orderItem);
            }

            _context.SaveChanges();

            // =========================
            // CREATE BILL
            // =========================

            var bill = new Bill
            {
                OrderId = order.OrderId,
                Subtotal = totalAmount,
                TotalAmount = totalAmount,
                BillDate = DateTime.Now
            };

            _context.Bills.Add(bill);

            _context.SaveChanges();

            // =========================
            // CLEAR CART
            // =========================

            HttpContext.Session.Remove("Cart");

            // =========================
            // ORDER SUCCESS
            // =========================

            return RedirectToAction(
                "OrderSuccess",
                new
                {
                    id = order.OrderId
                });
        }

        // =========================
        // ORDER SUCCESS
        // =========================

        public IActionResult OrderSuccess(int id)
        {
            var order = _context.Orders
                .FirstOrDefault(
                    x => x.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            var orderItems =
                _context.OrderItems
                .Where(x => x.OrderId == id)
                .Join(
                    _context.MenuItems,

                    orderItem =>
                        orderItem.MenuItemId,

                    menuItem =>
                        menuItem.MenuItemId,

                    (orderItem, menuItem) =>
                        new CartItem
                        {
                            MenuItemId =
                                menuItem.MenuItemId,

                            Name =
                                menuItem.Name,

                            Price =
                                orderItem.Price,

                            Quantity =
                                orderItem.Quantity
                        })
                .ToList();

            ViewBag.OrderItems = orderItems;

            return View(order);
        }

        // =========================
        // VIEW BILL
        // =========================

        public IActionResult Bill(int id)
        {
            // Find bill

            var bill = _context.Bills
                .FirstOrDefault(
                    x => x.OrderId == id);

            if (bill == null)
            {
                return NotFound();
            }

            // Find order

            var order = _context.Orders
                .FirstOrDefault(
                    x => x.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            // Find order items

            var orderItems =
                _context.OrderItems
                .Where(x => x.OrderId == id)
                .Join(
                    _context.MenuItems,

                    orderItem =>
                        orderItem.MenuItemId,

                    menuItem =>
                        menuItem.MenuItemId,

                    (orderItem, menuItem) =>
                        new CartItem
                        {
                            MenuItemId =
                                menuItem.MenuItemId,

                            Name =
                                menuItem.Name,

                            Price =
                                orderItem.Price,

                            Quantity =
                                orderItem.Quantity
                        })
                .ToList();

            // Send order to view

            ViewBag.Order = order;

            // Send items to view

            ViewBag.OrderItems = orderItems;

            // Send bill as model

            return View(bill);
        }

        // =========================
        // GET CART
        // =========================

        private List<CartItem> GetCart()
        {
            var cartJson =
                HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            return JsonSerializer.Deserialize<List<CartItem>>(
                       cartJson)
                   ?? new List<CartItem>();
        }

        // =========================
        // SAVE CART
        // =========================

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson =
                JsonSerializer.Serialize(cart);

            HttpContext.Session.SetString(
                "Cart",
                cartJson);
        }
    }
}