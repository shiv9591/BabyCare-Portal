using Infra;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Web.ViewComponents
{
    public class ArticleCategoryVC:ViewComponent
    {
        ICartRepo cartRepo;
        CompanyContext cntx;

        public ArticleCategoryVC(CompanyContext cntx)
        {
           this.cntx=cntx;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
           var categories=await cntx.articleCategories.OrderBy(a=>a.ArticleCategoryName).ToListAsync();
            return View(categories);
        }
    }
}
