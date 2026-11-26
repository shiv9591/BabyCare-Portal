using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IProductRepo:IGeneric<Product>
    {
        Task<List<Product>> Getall();
        Task<List<Product>> GetByCategory(Int64 catid);
    }
}
