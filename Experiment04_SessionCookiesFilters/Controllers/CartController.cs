using Microsoft.AspNetCore.Mvc;
using Experiment04_SessionCookiesFilters.Models;
using System.Text.Json;
using Experiment04_SessionCookiesFilters.Filters;

namespace Experiment04_SessionCookiesFilters.Controllers
{
    [ControllerLoggingFilter]
    public class CartController : Controller
    {
        private const string CartKey = "ShoppingCart";

        private static readonly List<Product> Products = new()
        {
            new Product
            {
                ProductId = 1,
                Name = "Laptop",
                Price = 45000
            },
            new Product
            {
                ProductId = 2,
                Name = "Mouse",
                Price = 500
            },
            new Product
            {
                ProductId = 3,
                Name = "Keyboard",
                Price = 1200
            },
            new Product
            {
                ProductId = 4,
                Name = "Headphones",
                Price = 1500
            }
        };

        // Display available products
        public IActionResult Index()
        {
            return View(Products);
        }

        // Retrieve cart from session
        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartKey);

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson)
                   ?? new List<CartItem>();
        }

        // Save cart into session
        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                CartKey,
                JsonSerializer.Serialize(cart));
        }

        // Add product to cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart(int id)
        {
            var product = Products.FirstOrDefault(
                p => p.ProductId == id);

            if (product == null)
            {
                return NotFound();
            }

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(
                c => c.ProductId == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);

            TempData["Message"] = "Product added to cart!";

            return RedirectToAction(nameof(Index));
        }

        // Display shopping cart
        public IActionResult ViewCart()
        {
            return View(GetCart());
        }

        // Remove product from cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();

            cart.RemoveAll(c => c.ProductId == id);

            SaveCart(cart);

            return RedirectToAction(nameof(ViewCart));
        }

        // Clear entire shopping cart
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartKey);

            return RedirectToAction(nameof(ViewCart));
        }
    }
}