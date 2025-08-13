using Microsoft.AspNetCore.Mvc;

namespace RegisterationApplication.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
