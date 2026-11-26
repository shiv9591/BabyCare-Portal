using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Web.Areas.StoreArea.Controllers
{
    [Area("StoreArea")]
    public class ProductCategoryController : Controller
    {
        IStoreRepo repo;
        public ProductCategoryController(IStoreRepo repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            var prodcategory= await repo.GetProductCategory();
            return View(prodcategory);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductCategory rec)
        {
            if(ModelState.IsValid)
            {
               await repo.AddProductCategory(rec);
                TempData["IsSuccess"] = "Product Category Add SuccesFully";
                RedirectToAction("Index");
            }
            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var prodcategory=await repo.GetProductCategoryById(id);
            if (prodcategory == null)
              { return NotFound(); }



            return View(prodcategory);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(ProductCategory rec)
        {
            if (ModelState.IsValid)
            {
               var res= await repo.UpdateProductCategory(rec);
                if(res)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var prodcategory = await repo.GetProductCategoryById(id);

            if (prodcategory == null)
            {
                return NotFound();
            }

            return View(prodcategory);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Int64 id)
        {
            await repo.DeleteProductCategory(id);

            return RedirectToAction("Index");
        }
    }
}
