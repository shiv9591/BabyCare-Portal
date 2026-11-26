using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IProductCategoryRepo
    {
        Task<List<ProductCategory>> Getall();
    }
}
