using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class MenuVC:ViewComponent
    {
        IProductCategoryRepo repo;

        public MenuVC(IProductCategoryRepo prepo)
        {
            this.repo = prepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res = await repo.Getall();
            return View(res);
        }
    }
}
