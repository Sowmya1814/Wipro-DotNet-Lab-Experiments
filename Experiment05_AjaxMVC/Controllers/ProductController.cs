using Microsoft.AspNetCore.Mvc;
using Experiment05_AjaxMVC.Data;

namespace Experiment05_AjaxMVC.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View(SampleData.Products);
        }

        [HttpGet]
        public IActionResult Search(string? query)
        {
            var products = SampleData.Products
                .Where(p =>
                    string.IsNullOrWhiteSpace(query) ||
                    p.Name.Contains(query,
                        StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(query,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Json(new
            {
                count = products.Count,
                products = products
            });
        }

        [HttpGet]
        public IActionResult ProductList(string? query)
        {
            var products = SampleData.Products
                .Where(p =>
                    string.IsNullOrWhiteSpace(query) ||
                    p.Name.Contains(query,
                        StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(query,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            return PartialView("_ProductList", products);
        }
    }
}