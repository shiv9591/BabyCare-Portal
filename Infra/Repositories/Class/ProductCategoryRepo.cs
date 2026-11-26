using Core;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Class
{
    public class ProductCategoryRepo:IProductCategoryRepo
    {
        CompanyContext cntx;

        public ProductCategoryRepo(CompanyContext cntx)
        {
           this.cntx = cntx;
        }

        public async Task<List<ProductCategory>> Getall()
        {
            return await cntx.ProductCategories.ToListAsync();
        }
    }
}
