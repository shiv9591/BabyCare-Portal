using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Threading.Tasks;
using Web.CustAuth;

namespace Web.Areas.StoreArea.Controllers
{
    [Area("StoreArea")]
    [StoreAuth]
    public class OrdersController : Controller
    {
        IOrderRepo orderrepo;
        IDispatchAgencyRepo dispatchAgencyRepo;
        public OrdersController(IOrderRepo orderrepo, IDispatchAgencyRepo dispatchAgencyRepo)
        {
            this.orderrepo = orderrepo;
            this.dispatchAgencyRepo = dispatchAgencyRepo;
        }
        
        public async Task<IActionResult> GetOrders()
        {
            var res =await this.orderrepo.GetAll();
            return View(res);
        }
        public async Task<IActionResult> Details( Int64 orderid)
        {
            var rec =await this.orderrepo.GetOrderById(orderid);
            return View(rec);
        }

        public async Task<IActionResult> DispatchDetails(Int64 orderid)
        {
            var rec = await this.orderrepo.GetOrderById(orderid);
            if (rec == null)
            {
                return NotFound();
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> DispatchOrder(Int64 orderid)
        {
            var order = await this.orderrepo.GetOrderById(orderid);

            if (order == null)
            {
                TempData["Message"] = "Order not found!";
                return RedirectToAction("GetOrders");
            }
            ViewBag.ProductOrderID = order.ProductOrderID;
            ViewBag.UserName = order.Users?.FirstName;
            ViewBag.IsPaid = order.IsPaid;

            // Calculate total amount
            decimal totalAmount = 0;

            foreach (var item in order.ProductOrderDetails)
            {
                totalAmount += item.Qty * item.Price;
            }

            ViewBag.TotalAmount = totalAmount;

            // Dispatch agency dropdown
            ViewBag.DispatchAgencys = new SelectList(
                await this.dispatchAgencyRepo.GetAll(),
                "DispatchAgencyID",
                "AgencyName"
            );

            return View();


            //ViewBag.ProductOrderID = orderid;
            //ViewBag.DispatchAgencys=new SelectList(await this.dispatchAgencyRepo.GetAll(),
            //    "DispatchAgencyID", "AgencyName");
            //return View();
        }
        [HttpPost]
        public async Task<IActionResult> DispatchOrder(OrderDispatch rec)
        {
            ViewBag.dispatchAgencys=rec.OrderDispatchID;
            ViewBag.DispatchAgencys = new SelectList(await this.dispatchAgencyRepo.GetAll(),
               "DispatchAgencyID", "AgencyName", rec.DispatchAgencyID);

            var order = await this.orderrepo.GetOrderById(rec.ProductOrderID);

            if (order != null)
            {
                ViewBag.ProductOrderID = order.ProductOrderID;
                ViewBag.UserName = order.Users?.FirstName;
                ViewBag.IsPaid = order.IsPaid;

                decimal totalAmount = 0;

                foreach (var item in order.ProductOrderDetails)
                {
                    totalAmount += item.Qty * item.Price;
                }

                ViewBag.TotalAmount = totalAmount;
            }


            if (ModelState.IsValid)
            {
                var res = await this.orderrepo.DispatchOrder(rec);
                if(res.IsSuccess)
                {
                    TempData["Message"] = res.Message;
                   return RedirectToAction("GetOrders");
                }
                else
                {
                    TempData["Message"]=res.Message;
                    return View(rec);
                }
            }
            return View(rec);
        }


    }
}
