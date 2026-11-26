using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class DispatchOrderVC:ViewComponent
    {
        IOrderRepo orepo;
        public DispatchOrderVC(IOrderRepo orepo)
        {
            this.orepo = orepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res = await this.orepo.GetDispatchOrders();
            return View(res);
        }
    }
}
