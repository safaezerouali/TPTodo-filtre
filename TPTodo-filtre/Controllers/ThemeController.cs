using Microsoft.AspNetCore.Mvc;

namespace TPTodo_filtre.Controllers
{
    public class ThemeController : Controller
    {
        public IActionResult Switch(string theme)
        {
           

            // Enregistrer le cookie :
            CookieOptions options = new CookieOptions()
            {
                Expires = DateTime.Now.AddDays(30)
            };

            Response.Cookies.Append("theme", theme, options);

            // détecter automatiquement la page d’où tu viens
            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}