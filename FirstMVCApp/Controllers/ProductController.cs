using FirstMVCApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public string GetString()
        {
            return "Hello";
        }

        public JsonResult GetProduct()
        {
            return Json(new Product[] 
            {
            new Product() { Id = 1, Name = "labtop", Quantity = 30 },
            new Product() { Id = 2, Name = "Desktop", Quantity = 20 },
            new Product() { Id = 3, Name = "Tablet", Quantity = 40}
            });
        }
    }
}
