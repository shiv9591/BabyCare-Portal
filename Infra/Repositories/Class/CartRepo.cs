using Core;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories.Class
{
    public class CartRepo : ICartRepo
    {
        CompanyContext cntx;

        public CartRepo(CompanyContext companyContext)
        {
            this.cntx = companyContext;
        }
        public async Task<RepoResultDto> AddToCart(long userid,long prodid,long offerid)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
                // check product exist in cart
                var prod =await this.cntx.Carts.SingleOrDefaultAsync(p => p.UserID == userid && p.ProductID == prodid);

                if (prod != null)
                {
                    //if yes
                    prod.Qty++;
                    prod.OfferID = offerid;
                   await this.cntx.SaveChangesAsync();
                }
                else
                {
                    // Find product 
                    var prodrec = await this.cntx.Products.FindAsync(prodid);
                    
                    // No add this cart
                    Cart cartrec = new Cart();
                    cartrec.UserID = userid;
                    cartrec.ProductID = prodid;
                    cartrec.OfferID = offerid;
                    cartrec.Price = prodrec.Price;
                    cartrec.Qty = 1;
                    cartrec.CartDate = DateTime.Now;
                   
                    await this.cntx.Carts.AddAsync(cartrec);
                    await this.cntx.SaveChangesAsync();

                }
                res.IsSuccess = true;
                res.Message = "Product Added To Cart!...";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message= ex.Message;
            }
            return res;
        }

    

        public async Task<int> GetCartCount(long userid)
        {
           int cnt=await this.cntx.Carts.Where(p=>p.UserID == userid).CountAsync();
            return cnt;
        }

        public async Task<List<Cart>> GetCart(long userid)
        {
            var res =await this.cntx.Carts.Include(p => p.Product).Where(p => p.UserID == userid).ToListAsync();
            return res;
        }

        public async Task<RepoResultDto> RemoveCart(Int64 cartid)
        {
            RepoResultDto res=new RepoResultDto();

            try
            {
                var cart = await this.cntx.Carts.FindAsync(cartid);
                if (cart != null)
                {
                    this.cntx.Carts.Remove(cart);
                    await this.cntx.SaveChangesAsync();

                    res.IsSuccess = true;
                    res.Message = "Cart Removed!..";
                }
                else
                {
                    res.IsSuccess = false;
                    res.Message = "Cart not found!..";
                }
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = "Cart not found!..";
            }
            return res;
        }

        public async Task<RepoResultDto> UpdateCart(
      Int64 cartid,
      Int64 qty)
        {
            RepoResultDto res = new RepoResultDto();

            try
            {
                var cart = await this.cntx.Carts.FindAsync(cartid);

                if (cart == null)
                {
                    res.IsSuccess = false;
                    res.Message = "Cart item not found";
                    return res;
                }

                cart.Qty = qty;

                await this.cntx.SaveChangesAsync();

                res.IsSuccess = true;
                res.Message = "Quantity updated successfully";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }

            return res;
        }
    }
}




        
    

