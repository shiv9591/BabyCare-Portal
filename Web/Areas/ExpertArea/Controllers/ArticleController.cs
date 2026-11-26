using Core;
using Infra;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Areas.ExpertArea.Controllers
{
    [Area("ExpertArea")]
    public class ArticleController : Controller
    {
        IArticleRepo repo;
        CompanyContext cntx;
        IWebHostEnvironment env;

        public ArticleController(IArticleRepo repo,CompanyContext cntx,IWebHostEnvironment env)
        {
            this.repo = repo;
            this.cntx = cntx;
            this.env= env;
        }

        //public async Task<IActionResult> Index()
        //{
        //    var articles = await repo.GetAll();

        //    var data = articles.Select(a => new ArticleDto
        //    {
        //        ArticleID = a.ArticleID,
        //        ArticleTitle = a.ArticleTitle,
        //        ArticleTitleDesc = a.ArticleTitleDesc,
        //        ArticleCategoryName = a.ArticleCategory?.ArticleCategoryName,
        //        PhotoPathFile = a.PhotoPathFile
        //    }).ToList();

        //    return View(data);
           
        //}

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("ExpertID") == null)
            {
                return RedirectToAction(
                    "Login", "ManageExpert",
                    new { area = "" });
            }

            ViewBag.ArticleCategories = new SelectList(
                    cntx.articleCategories.ToList(),"ArticleCategoryID","ArticleCategoryName");
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Create(Article rec, IFormFile PhotoFile)
        {
            string expertId = HttpContext.Session.GetString("ExpertID");

            if (string.IsNullOrEmpty(expertId))
            {
                return RedirectToAction("Login", "ManageExpert",
                    new { area = "" });
            }

            rec.ExpertID = Convert.ToInt64(expertId);

            ModelState.Remove("Expert");
            ModelState.Remove("ArticleCategory");
            ModelState.Remove("PhotoPathFile");

            if (ModelState.IsValid)
            {
                if (PhotoFile != null && PhotoFile.Length > 0)
                {
                    string folder = Path.Combine(
                      env.WebRootPath, "ArticlePhoto");

                    Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid().ToString()
                        + Path.GetExtension(PhotoFile.FileName);

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await PhotoFile.CopyToAsync(stream);
                    }

                    //   rec.PhotoPathFile = fileName;
                    rec.PhotoPathFile = "/ArticlePhoto/" + fileName;
                }

                var res = await repo.Add(rec);

                if (res)
                {
                    return RedirectToAction("Index","ExpertHome",new {area="ExpertArea"});
                }
            }

            ViewBag.ArticleCategoryID = new SelectList(
                cntx.Set<ArticleCategory>().ToList(),
                "ArticleCategoryID",
                "ArticleCategoryName"

            );

            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
          ViewBag.ArticleCategoryID = new SelectList(cntx.articleCategories.ToList(),"ArticleCategoryID","ArticleCategoryName" );
            var rec = await this.repo.GetById(id);
            return View(rec);
        }
        [HttpPost]
        public  async Task<IActionResult> Edit(Article rec,IFormFile PhotoFile)
        {
            ViewBag.ArticleCategoryID = new SelectList(cntx.articleCategories.ToList(), "ArticleCategoryID", "ArticleCategoryName");

            if (ModelState.IsValid)
            {
               
                var existing = await repo.GetById(rec.ArticleID);

                if (existing == null)
                    return NotFound();

                // Update only editable fields
                existing.ArticleTitle = rec.ArticleTitle;
                existing.ArticleTitleDesc = rec.ArticleTitleDesc;
               
                existing.ArticleCategoryID = rec.ArticleCategoryID;


                // Upload new photo only if selected
                if (PhotoFile != null && PhotoFile.Length > 0)
                {
                    string folder = Path.Combine(
                        env.WebRootPath,
                        "ArticlePhoto"
                    );

                    Directory.CreateDirectory(folder);

                    string fileName = Guid.NewGuid().ToString()
                        + Path.GetExtension(PhotoFile.FileName);

                    string filePath = Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await PhotoFile.CopyToAsync(stream);
                    }

                    existing.PhotoPathFile = "/ArticlePhoto/" + fileName;
                }
                // Do not change existing.ExpertID
                // Do not change existing.PhotoPathFile

                await repo.Update(existing);

                return RedirectToAction("Index", "ExpertHome", new { area = "ExpertArea" });
            }
            return View(rec);
        }
      
       
// Delete GET - Show confirmation page
        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var rec = await repo.GetById(id);

            if (rec == null)
                return NotFound();

            return View(rec);
        }

        // Delete POST - Delete after confirmation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Int64 id)
        {
            bool result = await repo.Delete(id);

            if (result)
                return RedirectToAction("Index", "ExpertHome", new { area = "ExpertArea" });

            return NotFound();
        }




    }

}
    

