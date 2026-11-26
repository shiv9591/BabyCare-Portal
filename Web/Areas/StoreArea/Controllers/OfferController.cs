using Core;
using Infra.Repositories.Class;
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
    public class OfferController : Controller
    {
        IOfferRepo repo;
        IProductRepo productRepo;

        public OfferController(IOfferRepo repo,IProductRepo productRepo)
        {
            this.repo= repo;
            this.productRepo= productRepo;
        }
        public async Task<IActionResult> Index()
        {
            var res=await this.repo.GetAll();
            return View(res);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var Products= await this.productRepo.GetAll();

            ViewBag.Products = new SelectList(Products,
                "ProductID",
                "ProductName"
                );
        
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Offer rec)
        {
            if(ModelState.IsValid)
            {
                var res = await this.repo.Insert(rec);
                TempData["Message"] = res.Message;
                if(res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }

            // if validation fails than reload this products

            var products = await this.repo.GetAll();

            ViewBag.Products = new SelectList(
                products,
                "ProductID",
                "ProductName",
                rec.ProductID
            );

            return View(rec);
        }

        [HttpGet]

        public async Task<IActionResult> Edit(Int64 id)
        {
            var res=await this.repo.GetByID(id);
            return View(res);
        }

        [HttpPost]

        public async Task<IActionResult> Edit(Offer rec)
        {
            if(ModelState.IsValid)
            {
                var res=await this.repo.Update(rec);
                TempData["Message"]= res.Message;
                if(res.IsSuccess)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(rec) ;
        }

        [HttpGet]

        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.repo.Delete(id);
            TempData["Message"]=res.Message;
            return RedirectToAction("Index");
        }
    }
}
