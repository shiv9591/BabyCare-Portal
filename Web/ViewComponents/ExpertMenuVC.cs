using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class ExpertMenuVC : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}