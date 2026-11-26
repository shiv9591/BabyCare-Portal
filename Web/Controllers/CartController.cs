using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Shared;
using System;
using System.Threading.Tasks;
using Web.CustAuth;

namespace Web.Controllers
{

    public class CartController : Controller
    {
        ICartRepo CartRepo;
        IOrderRepo OrderRepo;
        
        public CartController(ICartRepo CartRepo,IOrderRepo orderRepo)
        {
            this.CartRepo = CartRepo;
            this.OrderRepo = orderRepo;
        }
        public async Task<IActionResult> AddToCart(Int64 prodid,  Int64 offerid=0)
        {
            string useridstring = HttpContext.Session.GetString("UserID");

         
            if (string.IsNullOrEmpty(useridstring))
            {
               
                HttpContext.Session.SetString(
                    "ProductID",
                    prodid.ToString()
                );

             
                HttpContext.Session.SetString(
                    "OfferID",
                    offerid.ToString()
                );

             
                return RedirectToAction(
                    "SignIn",
                    "ManageUser"
                );
            }

            Int64 userid =  Convert.ToInt64(useridstring);

          
            var res = await CartRepo.AddToCart(
               userid,
                prodid,
                offerid
            );

            TempData["Message"] = res.Message;

            return RedirectToAction(
                "GetProducts",
                "Home"
            );
        }

        [HttpGet]
        [UserAuth]
        public async Task<IActionResult> GetCart()
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            var res =await this.CartRepo.GetCart(userid);
            return View(res);
        }

        [HttpGet]
        [UserAuth]

        public async Task<IActionResult> DeleteCart(Int64 cartid)
        {
            var res = await this.CartRepo.RemoveCart(cartid);
            TempData["Message"] = res.Message;
            return RedirectToAction("GetCart");
        }
       
        public IActionResult MakePayment(PaymentModeEnum paymentmode)
        {
            if(paymentmode==PaymentModeEnum.CashOnDelivary)
            {
                return RedirectToAction("PlaceOrder",new {paymentmode});
            }
            else
            {
                return RedirectToAction("PaymentGatway",new { paymentmode = paymentmode});
            }
           
        }
        [UserAuth]
        public async Task<IActionResult> PlaceOrder(PaymentModeEnum paymentmode)
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserID"));
            var res =await this.OrderRepo.PlaceOrder(userid, paymentmode);
            if(res.IsSuccess)
            {
                ViewBag.Message = res.Message;
                return View();
            }
            else
            {
                TempData["Message"] = res.Message;
                return RedirectToAction("GetCart");
            }
       
        }
        [UserAuth]
        public IActionResult PaymentGatway(PaymentModeEnum paymentmode)
        {
            ViewBag.PaymentMode = paymentmode;
            return View();
        }
        [UserAuth]
        public IActionResult AcceptPayment(PaymentGatewayDto rec,PaymentModeEnum PaymentMode)
        {
            return RedirectToAction("PlaceOrder" ,new { paymentmode= PaymentMode });
        }

        [HttpPost]
        [UserAuth]
      
        public async Task<IActionResult> UpdateCart(long cartid, long qty)
        {
            var res = await CartRepo.UpdateCart(cartid, qty);

            TempData["Message"] = res.Message;

            return RedirectToAction("GetCart");
        }
    }
}
