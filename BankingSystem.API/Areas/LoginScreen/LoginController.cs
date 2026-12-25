using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.API.Areas.LoginScreen
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
