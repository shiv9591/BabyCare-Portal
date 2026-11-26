using Core;
using Infra.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Interface
{
    public interface IStoreRepo
    {
        Task<LoginStoreResultDto> Login(LoginDto rec);

        Task<bool> SignIn(StoreDto rec);
        Task<RepoResultDto> ChangePasswod(ChangePasswordDto rec, Int64 id);

        // Product category method
        Task<List<ProductCategory>> GetProductCategory();
        Task<ProductCategory> GetProductCategoryById(Int64 id);

        Task<bool> AddProductCategory(ProductCategory rec);

        Task<bool> UpdateProductCategory(ProductCategory rec);

        Task<bool> DeleteProductCategory(Int64 id);

        //Mfg methods

        Task<List<Mfg>> GetMfg();

        Task<Mfg> GetMfgById(Int64 id);

        Task<bool> AddMfg(Mfg rec);

        Task<bool> UpdateMfg(Mfg rec);

        Task<bool> DeleteMfg(Int64 id);


        // Product Methods all

        Task<List<Product>> GetProduct();

        Task<Product> GetProductById(Int64 id);

        Task<bool> AddProduct(Product rec);

        Task<bool> UpdateProduct(Product rec);

        Task<bool> DeleteProduct(Int64 id);
        Task<IEnumerable<Store>> GetStores();

    }
}
