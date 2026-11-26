using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Web.CustAuth
{
    public class UserAuth : ActionFilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {

            if (context.HttpContext.Request.RouteValues["id"] != null)
            {
                context.HttpContext.Session.SetString("ProductID", context.HttpContext.Request.RouteValues["id"].ToString());
            }


            if (context.HttpContext.Session.GetString("UserID") == null)
            {
                context.Result = new RedirectToActionResult("SignIn", "ManageUser", new { area = "" });
            }
        }
    }
}
