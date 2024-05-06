using Microsoft.AspNetCore.Mvc;

namespace BookSale.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
