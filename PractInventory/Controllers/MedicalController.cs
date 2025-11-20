using Microsoft.AspNetCore.Mvc;

namespace PractInventory.Controllers
{
    public class MedicalController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
