using Microsoft.AspNetCore.Mvc;

namespace TPTodo_filtre.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View(); 
        }

        [HttpPost]
        public IActionResult Connect(string username, string role)
        {
            // stocke  dans la session
            HttpContext.Session.SetString("login", username);
            HttpContext.Session.SetString("role", role);

            return RedirectToAction("Index", "Todos");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); 
            return RedirectToAction("Index", "Login");
        }

    }
}
