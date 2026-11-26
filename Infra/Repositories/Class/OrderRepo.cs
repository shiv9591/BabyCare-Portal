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
    public class OrderRepo : IOrderRepo
    {
        CompanyContext cntx;
        ICartRepo crepo;

        public OrderRepo(CompanyContext cntx,ICartRepo crepo)
        {
            this.cntx = cntx;
             this.crepo= crepo;
          
        }

        public async Task<RepoResultDto> DispatchOrder(OrderDispatch rec)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
              await  this.cntx.AddAsync(rec);
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "Order Dispatch Succesfully!!!";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }
            return res;
        }

        public async Task<List<ProductOrder>> GetAll()
        {
          return await this.cntx.ProductOrders.Include(x => x.Users).ToListAsync();  
        }

        public async Task<List<ProductOrder>> GetDispatchOrders()
        {
            var res = from t in this.cntx.ProductOrders
                      join t1 in this.cntx.OrderDispatchs
                      on t.ProductOrderID
                      equals t1.ProductOrderID
                      select t;
            return await res.ToListAsync();
        }

        public async Task<List<ProductOrder>> GetMyOrders(long userid)
        {
            var orders = await cntx.ProductOrders
                    .Where(x => x.UserID == userid)
                    .Include(x => x.ProductOrderDetails)
                    .ThenInclude(x => x.Product)
                    .OrderByDescending(x => x.OrderDate)
                    .ToListAsync();

            return orders;
        }

        public async Task<List<ProductOrder>> 
            GetNewOrders()
        {
            var res = from t in this.cntx.ProductOrders
                      where ! (from t1 in this.cntx.OrderDispatchs
                             select t1.ProductOrderID).Contains(t.ProductOrderID)
                      select t;

            return await res.ToListAsync();


     //var dispatched = from t in
     //         this.cntx.OrderDispatchs
     //                        select t.ProductOrderID;

     //       var orders = from t in
     //                      this.cntx.ProductOrders
     //                    where ! dispatched.ToList()
     //                    .Contains(t.ProductOrderID)
     //                    select t;

             
        }

        public async Task<ProductOrder> GetOrderById(long id)
        {
            var res = await this.cntx.ProductOrders
        .Include(p => p.Users)
        .Include(p => p.ProductOrderDetails)
            .ThenInclude(p => p.Product)
        .Include(p => p.ProductOrderPayments)
        .Include(p => p.OrderDispatches)
            .ThenInclude(p => p.DispatchAgency)
        .FirstOrDefaultAsync(p => p.ProductOrderID == id);

            return res;
        }

        public async Task<RepoResultDto> PlaceOrder(long userid, PaymentModeEnum paymentmode)
        {
            RepoResultDto res = new RepoResultDto();

            try
            {
                //create record
                ProductOrder orec = new ProductOrder();
                orec.OrderDate = DateTime.Now;
                if (paymentmode == PaymentModeEnum.CashOnDelivary)
                {
                    orec.IsPaid = false;
                }
                else
                {
                    orec.IsPaid = true;
                }
                orec.UserID = userid;

                //order det
                //fatch all cart record

                var cart = await this.crepo.GetCart(userid);
                decimal amount = 0;
                foreach (var temp in cart)
                {
                    ProductOrderDetail detail = new ProductOrderDetail();
                    detail.ProductID = temp.ProductID;
                    detail.Price = temp.Price;
                    detail.Qty = temp.Qty;
                    orec.ProductOrderDetails.Add(detail);
                    amount += temp.Price * temp.Qty;

                }

                //order payment

                ProductOrderPayment opayment = new ProductOrderPayment();

                opayment.PaymentDate = DateTime.Now;
                opayment.PaymentMode = paymentmode;
                opayment.PaymentAmount = amount;
                orec.ProductOrderPayments.Add(opayment);

                await this.cntx.ProductOrders.AddAsync(orec);
                await this.cntx.SaveChangesAsync();

                //remove cart detais are empty
                var newcart = await this.crepo.GetCart(userid);
                foreach (var temp in newcart)
                {
                    this.cntx.Remove(temp);

                }
                await this.cntx.SaveChangesAsync();

                res.IsSuccess = true;
                string uname = this.cntx.Users.Find(userid).FirstName;
                string productNames = string.Join(", ", cart.Select(x => x.Product.ProductName));


                res.Message =
                         $"Order ID: {orec.ProductOrderID}, \n" +
                         $"User: {uname},\n " +
                         $"Products: {productNames},\n " +
                         $"Amount: ₹{amount}\n"+
                         $"Order placed successfully.";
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
