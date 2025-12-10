using Microsoft.AspNetCore.Mvc.Filters;

namespace TPTodo_filtre.Filtres
{
    public class LogFilter : Attribute, IActionFilter
    // Il implémente IActionFilter : deux méthodes sont disponibles(OnActionExecuting/OnActionExecuted   )
    {
        private static readonly string logPath = "Logs/log.txt";
        // OnActionExecuting  → avant l'exécution d'une action
        public void OnActionExecuting(ActionExecutingContext context)
        {
        }
        //OnActionExecuted   → après l'exécution d'une action
        public void OnActionExecuted(ActionExecutedContext context)
        {
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string user = context.HttpContext.Session.GetString("login") ?? "Anonymous";
            string controller = context.Controller.GetType().Name;
            string action = context.ActionDescriptor.DisplayName;

            string line = $"{date} - {user} - {controller} - {action}";

            // Créer dossier Logs si inexistant
            if (!Directory.Exists("Logs"))
                Directory.CreateDirectory("Logs");

            File.AppendAllText(logPath, line + Environment.NewLine);
        }
    }
}
