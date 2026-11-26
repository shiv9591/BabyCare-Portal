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
    public class ProductRepo : GenericRepo<Product>,IProductRepo
    {
        CompanyContext cntx;

        public ProductRepo (CompanyContext cntx):base(cntx)
        {
            this.cntx= cntx;
        }

        public async Task<List<Product>> Getall()
        {
            return await cntx.Products.Include(p => p.Offers).ToListAsync();
        }

        public async Task<List<Product>> GetByCategory(long catid)
        {
           return await this.cntx.Products.Include(p => p.Offers).Where(p => p.ProductCategoryID == catid).ToListAsync();
        }
    }
}
