using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TPTodo_filtre.Filtres
{
    public class RoleFilter : Attribute, IAuthorizationFilter
    {
        private readonly string _role;

        public RoleFilter(string role)
        {
            _role = role;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            string? userRole = context.HttpContext.Session.GetString("role");

            // Pas connecté ou mauvais rôle : accès interdit
            if (string.IsNullOrEmpty(userRole) || userRole != _role)
            {
                context.Result = new ContentResult
                {
                    Content = "Accès refusé. Vous n'avez pas les autorisations nécessaires.",
                    StatusCode = 403
                };
            }
        }
    }
}
