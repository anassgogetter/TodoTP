using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CorrectionTodo.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SessionAuthorizeFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var session = context.HttpContext.Session;
            string users = session.GetString("Users");

            if (string.IsNullOrEmpty(users))
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }
        }
    }
}
