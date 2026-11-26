using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Web.CustAuth
{
    public class AdminAuth : ActionFilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (context.HttpContext.Session.GetString("AdminID") == null)
            {
                context.Result = new RedirectToActionResult(
                    "SignIn", "ManageAdmin", new { area = "" });
            }  
        }
    }
}
