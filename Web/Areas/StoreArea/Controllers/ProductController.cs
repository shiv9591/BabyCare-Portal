using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

namespace Web.Areas.StoreArea.Controllers
{
    [Area("StoreArea")]
    public class ProductController : Controller
    {
        public IStoreRepo repo; 
        IWebHostEnvironment env;

        public ProductController(IStoreRepo repo,IWebHostEnvironment evn)
        {
            this.repo = repo;
            this.env = evn;
        }


        public async Task<IActionResult> Index()
        {
            var prod = await repo.GetProduct();

            return View(prod);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await Loaddropdown();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            await Loaddropdown();

            if (ModelState.IsValid)
            {
                if (product.PhotoFile == null || product.PhotoFile.Length == 0)
                {
                    ModelState.AddModelError("File", "Please File Upload");
                    
                    return View(product);
                }
                else
                {
                    string folderpath = Path.Combine(this.env.WebRootPath, "ProductPhotos");
                    string filepath = Path.Combine(folderpath, product.PhotoFile.FileName);
                    FileStream fs = new FileStream(filepath, FileMode.Create);
                    product.PhotoFile.CopyTo(fs);
                    fs.Close();

                    
                }
                product.ProductPhotoFile = "~/ProductPhotos/" + product.PhotoFile.FileName;
          


            }

          
                var result = await repo.AddProduct(product);

                if (result)
                {
                    return RedirectToAction("Index");
                }
            return View(product);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var prod = await repo.GetProductById(id);

            if (prod == null)
            {
                return NotFound();
            }
            await Loaddropdown();
            return View(prod);
        }


        //[HttpPost]
        //public async Task<IActionResult> Edit(Product rec)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var result = await repo.UpdateProduct(rec);

        //        if (result)
        //        {
        //            return RedirectToAction("Index");
        //        }
        //    }
        //    await Loaddropdown();

        //    return View(rec);
        //}

        [HttpPost]
        public async Task<IActionResult> Edit(Product rec)
        {
            var existingProduct = await repo.GetProductById(rec.ProductID);

            if (existingProduct == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Upload new photo if selected
                if (rec.PhotoFile != null && rec.PhotoFile.Length > 0)
                {
                    // Create folder if not exists
                    string folder = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "ProductPhotos"
                    );

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    // Generate unique file name
                    string fileName = Guid.NewGuid().ToString()
                                      + Path.GetExtension(rec.PhotoFile.FileName);

                    string filePath = Path.Combine(folder, fileName);

                    // Save image
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await rec.PhotoFile.CopyToAsync(stream);
                    }

                    // Save relative path
                    existingProduct.ProductPhotoFile = "/ProductPhotos/" + fileName;
                }

                // Update other fields
                existingProduct.StoreID = rec.StoreID;
                existingProduct.ProductName = rec.ProductName;
                existingProduct.ProductDesc = rec.ProductDesc;
                existingProduct.Price = rec.Price;
                existingProduct.ProductCategoryID = rec.ProductCategoryID;
                existingProduct.MfgID = rec.MfgID;

                var result = await repo.UpdateProduct(existingProduct);

                if (result)
                {
                    return RedirectToAction("Index");
                }
            }

            await Loaddropdown();

            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var prod = await repo.GetProductById(id);
            if (prod == null)
            {
                return NotFound();
            }

            return View(prod);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Int64 id)
        {
            await repo.DeleteProduct(id);

            return RedirectToAction("Index");
        }



        private async Task Loaddropdown()
        {
            var stores = await repo.GetStores();

            ViewBag.stores = stores
                .Select(x => new SelectListItem
                {
                    Value = x.StoreID.ToString(),
                    Text = x.StoreName
                })
                .ToList();

            var productcategorys = await repo.GetProductCategory();

            ViewBag.productcategorys = productcategorys
               .Select(x => new SelectListItem
               {
                   Value = x.ProductCategoryID.ToString(),
                   Text = x.ProductCategoryName
               })
               .ToList();


            var mfgs = await repo.GetMfg();

            ViewBag.mfgs = mfgs
              .Select(x => new SelectListItem
              {
                  Value = x.MfgID.ToString(),
                  Text = x.MfgName
              })
              .ToList();


        }
    }
}
