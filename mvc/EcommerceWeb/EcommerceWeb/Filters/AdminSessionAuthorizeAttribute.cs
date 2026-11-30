using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EcommerceWeb.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AdminSessionAuthorizeAttribute : ActionFilterAttribute
{
    public const string SessionKey = "AdminUsername";

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var adminUsername = context.HttpContext.Session.GetString(SessionKey);

        if (string.IsNullOrEmpty(adminUsername))
        {
            // Redirect to /Admin/Auth/Login
            context.Result = new RedirectToActionResult("Login", "Auth", new { area = "Admin" });
        }

        base.OnActionExecuting(context);
    }
}
