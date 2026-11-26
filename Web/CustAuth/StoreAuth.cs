using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Web.CustAuth
{
    public class StoreAuth : ActionFilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (context.HttpContext.Session.GetString("StoreID") == null)
            {
                context.Result = new RedirectToActionResult("Login", "ManageStore", new { area = "" });
            }
        }
    }
}
