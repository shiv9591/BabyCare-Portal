using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class CartCountVC:ViewComponent
    {
        ICartRepo cartRepo;

        public CartCountVC(ICartRepo cartRepo)
        {
            this.cartRepo = cartRepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            Int64 userid = Convert.ToInt64(
                HttpContext.Session.GetString("UserID")
            );

            int cnt = 0;

            if (userid > 0)
            {
                cnt = await this.cartRepo.GetCartCount(userid);
            }

            return View(cnt);
        }
    }
}
