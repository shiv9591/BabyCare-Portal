using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class CountryController : Controller
    {
       public IAdminRepo repo;

        public CountryController(IAdminRepo repo)
        {
            this.repo = repo;
        }

        // GET: /AdminArea/Country/Index
        public async Task<IActionResult> Index()
        {
            var countries = await repo.GetCountries();

            return View(countries);
        }

        // GET: Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        public async Task<IActionResult> Create(Country rec)
        {
            if (ModelState.IsValid)
            {
                await repo.AddCountry(rec);

                return RedirectToAction("Index");
            }

            return View(rec);
        }

        // GET: Edit
        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var country = await repo.GetCountryById(id);

            if (country == null)
            {
                return NotFound();
            }

            return View(country);
        }

        // POST: Edit
        [HttpPost]
        public async Task<IActionResult> Edit(Country rec)
        {
            if (ModelState.IsValid)
            {
                var result = await repo.UpdateCountry(rec);

                if (result)
                {
                    return RedirectToAction("Index");
                }
            }

            return View(rec);
        }

        // GET: Delete
        [HttpGet]
        public async Task<IActionResult> Delete(long id)
        {
            var country = await repo.GetCountryById(id);

            if (country == null)
            {
                return NotFound();
            }

            return View(country);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            await repo.DeleteCountry(id);

            return RedirectToAction("Index");
        }
    }

}
