using FirstMVCApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstMVCApp.Controllers
{
    [Route("test")]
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
        [HttpGet("byid/{id:int}")]
        public IActionResult GetProductById(int id)
        {
            if(id<=0)
            {
                return BadRequest();
            }
            else if(id >10)
            {
                return NotFound();
            }
            else
            {
                return Ok(new Product() { Id = id, Name = "Sample Name", Quantity = 20 });
            }

           return RedirectToAction("Index");

        }
      
    }
}
