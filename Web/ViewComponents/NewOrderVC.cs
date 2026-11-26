using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class NewOrderVC:ViewComponent
    {
        IOrderRepo orepo;
        public NewOrderVC(IOrderRepo orepo)
        {
            this.orepo = orepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res= await this.orepo.GetNewOrders();
            return View(res);
        }
    }
}
