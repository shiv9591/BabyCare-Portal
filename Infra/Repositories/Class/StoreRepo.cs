using Core;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Class
{
    public class StoreRepo : IStoreRepo
    {
        CompanyContext cntx;
        
        public StoreRepo(CompanyContext cntx)
        {
            this.cntx=cntx;
        }

        public async Task<RepoResultDto> ChangePasswod(ChangePasswordDto rec, long id)
        {
            RepoResultDto res = new RepoResultDto();
            var oldrec = this.cntx.Stores.Find(id);
            if (oldrec.Password == rec.OldPassword)
            {
                if (rec.NewPassword == rec.RetypePassword)
                {

                    oldrec.Password = rec.NewPassword;
                    this.cntx.SaveChanges();
                    res.IsSuccess = true;
                    res.Message = "Password Changed Successfully!";
                }
                else
                {
                    res.IsSuccess = false;
                    res.Message = "New and Retype Password are not Same!";
                }
            }
            else
            {

                res.IsSuccess = false;
                res.Message = "Invalid Old Password";
            }

            return res;
        }


        public async Task<LoginStoreResultDto> Login(LoginDto rec)
        {
            LoginStoreResultDto res = new LoginStoreResultDto();
            var ures = await this.cntx.Stores
                .SingleOrDefaultAsync(
                p => p.EmailID == rec.EmailID &&
                p.Password == rec.Password);


            if (ures != null)
            {
                res.IsLoggedIn = true;
              //  res.LoggedInID = ures.StoreID;
                res.LoggedInStoreId = ures.StoreID;
                res.LoggedInName = ures.StoreName;
            }
            else
            {
                res.IsLoggedIn = false;
                res.Messege = "Invalid Email ID and Password";
            }
            return res;



       //     var store = await cntx.Stores
       //.FirstOrDefaultAsync(x =>
       //    x.EmailID == rec.EmailID &&
       //    x.Password == rec.Password &&
       //    x.IsActive == true);


       //     if (store != null)
       //     {
       //         return new LoginResultDto
       //         {
       //             IsLoggedIn = true,
       //             LoggedInID = store.StoreID,
       //             LoggedInName = store.StoreName,
       //             Messege = "Login Successful"
       //         };
       //     }
            //return new LoginResultDto
            //{
            //    store.IsLoggedIn = false
            //    store.Messege = "Invalid Store ID or Password"
            //};
        }
        
            //return res;
       // }

        public async Task<bool> SignIn(StoreDto rec)
        {
            var res = await cntx.Stores
                .AnyAsync(x => x.EmailID == rec.EmailID);

            if (res)
            {
                return false;
            }

            Store store = new Store
            {
                StoreName = rec.StoreName,
                ContactPersonName = rec.ContactPersonName,
                Address = rec.Address,
                EmailID = rec.EmailID,
                MobileNo = rec.MobileNo,
                Password = rec.Password,
                IsActive = true,
                StoreRegistrationDate = DateTime.Now
            };

            cntx.Stores.Add(store);

            await cntx.SaveChangesAsync();

            return true;
        }


        public async Task<List<ProductCategory>> GetProductCategory()
        {
            return await cntx.ProductCategories
                .OrderBy(x => x.ProductCategoryID)
                .ToListAsync();
        }

        public  async Task<ProductCategory> GetProductCategoryById(Int64 id)
        {
         return await cntx.ProductCategories.FirstOrDefaultAsync(x=>x.ProductCategoryID == id);   
        }

        public async Task<bool> AddProductCategory(ProductCategory rec)
        {
             cntx.ProductCategories.Add(rec);
             await cntx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateProductCategory(ProductCategory rec)
        {
            var prodcategory = await cntx.ProductCategories
                 .FirstOrDefaultAsync(x => x.ProductCategoryID == rec.ProductCategoryID);

            if (prodcategory == null)
                return false;

            prodcategory.ProductCategoryName = rec.ProductCategoryName;
            prodcategory.ProductCategoryDesc = rec.ProductCategoryDesc;

            await cntx.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteProductCategory(Int64 id)
        {
            var prodcategory = await cntx.ProductCategories
               .FirstOrDefaultAsync(x => x.ProductCategoryID == id);

            if (prodcategory == null)
                return false;

           cntx.ProductCategories.Remove(prodcategory);

            await cntx.SaveChangesAsync();

            return true;
        }


        // all mfg method impements
        public async Task<List<Mfg>> GetMfg()
        {
            return await cntx.Mfgs
                .OrderBy(x => x.MfgID)
                .ToListAsync();
        }

        public async Task<Mfg> GetMfgById(Int64 id)
        {
            return await cntx.Mfgs.FirstOrDefaultAsync(x => x.MfgID == id);
        }

        public async Task<bool> AddMfg(Mfg rec)
        {
            cntx.Mfgs.Add(rec);
            await cntx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateMfg(Mfg rec)
        {
            var res = await cntx.Mfgs
                 .FirstOrDefaultAsync(x => x.MfgID == rec.MfgID);

            if (res == null)
                return false;

            res.MfgName = rec.MfgName;
            res.Address = rec.Address;
            res.EmailID = rec.EmailID;
            res.MobileNo = rec.MobileNo;
            res.ContactPersonName= rec.ContactPersonName;

            await cntx.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteMfg(Int64 id)
        {
            var res = await cntx.Mfgs
               .FirstOrDefaultAsync(x => x.MfgID == id);

            if (res == null)
                return false;

            cntx.Mfgs.Remove(res);

            await cntx.SaveChangesAsync();

            return true;
        }


        // product method implementaion  

        public async Task<List<Product>> GetProduct()
        {
           return await cntx.Products
                  .Include(x => x.Store)
                  .Include(x => x.ProductCategory)
                  .Include(x => x.mfg)
                  .OrderBy(x=>x.ProductID)
                  .ToListAsync();
        }

        public async Task<Product> GetProductById(Int64 id)
        {
            return await cntx.Products
               .Include(x => x.Store)
               .Include(x => x.ProductCategory)
               .Include(x => x.mfg)
               .FirstOrDefaultAsync(x=>x.ProductID == id);
        }

        public async Task<bool> AddProduct(Product rec)
        {
            cntx.Products.Add(rec);
            await cntx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateProduct(Product rec)
        {
           var res= await cntx.Products.FirstOrDefaultAsync(x=>x.ProductID==rec.ProductID);

            if (res == null)
                return false;

            res.StoreID = rec.StoreID;
            res.ProductName = rec.ProductName;
            res.ProductDesc = rec.ProductDesc;
            res.Price = rec.Price;
            res.ProductCategoryID = rec.ProductCategoryID;
            res.MfgID = rec.MfgID;
            res.ProductPhotoFile = rec.ProductPhotoFile;

            await cntx.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteProduct(Int64 id)
        {
            var res = await cntx.Products
                .FirstOrDefaultAsync(x => x.ProductID == id);

            if (res == null)
                return false;

            cntx.Products.Remove(res);

            await cntx.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Store>> GetStores()
        {
            return await cntx.Stores.ToListAsync();
        }
    }
}
