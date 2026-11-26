using Core;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Web.Areas.AdminArea.Controllers
{
    [Area("AdminArea")]
    public class ArticleCategoryHomeController : Controller
    {
         IArticleCategoryRepo repo;

        public ArticleCategoryHomeController(
            IArticleCategoryRepo repository)
        {
            repo = repository;
        }

        // List
        public async Task<IActionResult> Index()
        {
            var data = await repo.GetAll();
            return View(data);
        }

        // Add form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save category
        [HttpPost]
        public async Task<IActionResult> Create(
            ArticleCategory rec)
        {
            if (!ModelState.IsValid)
                return View(rec);

            bool result = await repo.Add(rec);

            if (result)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("",
                "Category could not be saved.");

            return View(rec);
        }

        // Edit form
        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var rec = await repo.GetById(id);

            if (rec == null)
                return NotFound();

            return View(rec);
        }

        // Update category
        [HttpPost]
   
        public async Task<IActionResult> Edit(
            ArticleCategory rec)
        {
            if (!ModelState.IsValid)
                return View(rec);

            var existing = await repo.GetById(
                rec.ArticleCategoryID);

            if (existing == null)
                return NotFound();

            existing.ArticleCategoryName =
                rec.ArticleCategoryName;

            await repo.Update(existing);

            return RedirectToAction(nameof(Index));
        }

        // Delete confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(long id)
        {
            var rec = await repo.GetById(id);

            if (rec == null)
                return NotFound();

            return View(rec);
        }

        // Confirm delete
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(
            long id)
        {
            bool result = await repo.Delete(id);

            if (!result)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}