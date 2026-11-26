using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class StateController : Controller
    {
        public IAdminRepo repo;

        public StateController(IAdminRepo repo)
        {
            this.repo = repo;
        }

       
        public async Task<IActionResult> Index()
        {
            var States = await repo.GetMfg();

            return View(States);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCountries();
            return View();
        }

    
        [HttpPost]
        public async Task<IActionResult> Create(State state)
        {
            var result = await repo.AddMfg(state);

            if (result)
            {
                return RedirectToAction("Index");
            }

            await LoadCountries();

            return View(state);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var state = await repo.GetStateById(id);

            if (state == null)
            {
                return NotFound();
            }
            await LoadCountries();
            return View(state);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(State rec)
        {
            if (ModelState.IsValid)
            {
                var result = await repo.UpdateState(rec);

                if (result)
                {
                    return RedirectToAction("Index");
                }
            }
            await LoadCountries();

            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(long id)
        {
            var state = await repo.GetStateById(id);

            if (state == null)
            {
                return NotFound();
            }

            return View(state);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            await repo.DeleteState(id);

            return RedirectToAction("Index");
        }


 
        private async Task LoadCountries()
        {
            var countries = await repo.GetCountries();

            ViewBag.Countries = countries
                .Select(x => new SelectListItem
                {
                    Value = x.CountryID.ToString(),
                    Text = x.CountryName
                })
                .ToList();
        }
    }
}
