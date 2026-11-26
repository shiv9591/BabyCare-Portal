using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Web.Areas.StoreArea.Controllers
{
    [Area("StoreArea")]
    public class MfgController : Controller
    {
        public IStoreRepo repo;

        public MfgController(IStoreRepo repo)
        {
            this.repo = repo;
        }


        public async Task<IActionResult> Index()
        {
            var mfgs = await repo.GetMfg();

            return View(mfgs);
        }


        [HttpGet]
        public IActionResult Create()
        {         
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Mfg mfg)
        {
            if(ModelState.IsValid)
            {
                var result = await repo.AddMfg(mfg);

                if (result)
                {
                    TempData["IsSuccess"] = "Mfg Add SuccesFully";
                    return RedirectToAction("Index");
                }
            }
            return View(mfg);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var mfg = await repo.GetMfgById(id);

            if (mfg == null)
            {
                return NotFound();
            }
        
            return View(mfg);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(Mfg rec)
        {
            if (ModelState.IsValid)
            {
                var result = await repo.UpdateMfg(rec);

                if (result)
                {
                    return RedirectToAction("Index");
                }
            }
          

            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var mfg = await repo.GetMfgById(id);

            if (mfg == null)
            {
                return NotFound();
            }

            return View(mfg);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Int64 id)
        {
            await repo.DeleteMfg(id);

            return RedirectToAction("Index");
        }



     
    }
}
