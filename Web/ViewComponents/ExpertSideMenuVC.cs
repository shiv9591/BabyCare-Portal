using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class ExpertSideMenuVC : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}