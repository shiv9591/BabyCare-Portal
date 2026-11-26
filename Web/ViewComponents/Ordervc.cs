using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class Ordervc:ViewComponent
    {
        IOrderRepo repo;
        public Ordervc(IOrderRepo repo)
        {
            this.repo = repo;
        }
        public async Task<IViewComponentResult> InvokeAsync(Int64 orderid)
        {
            var orec = await this.repo.GetOrderById(orderid);
            if (orec == null)
            {
                return Content("Order not found");
            }
            return View(orec);
        }
    }
}
