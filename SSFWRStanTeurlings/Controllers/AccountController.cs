using Microsoft.AspNetCore.Mvc;

namespace SSFWRStanTeurlings.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult StudentProfile()
        {
            return View();
        }

        public IActionResult KantineProfile()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}
