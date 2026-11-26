using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Web.ViewComponents
{
    public class SideMenuVC:ViewComponent
    {
        IProductRepo repo;
        IProductCategoryRepo pcrepo;

        public SideMenuVC(IProductRepo prepo,IProductCategoryRepo pcrepo)
        {
            this.repo = prepo;
            this.pcrepo = pcrepo;
        }
      
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res=await repo.Getall();
            return View(res);
        }

     
    }
}
