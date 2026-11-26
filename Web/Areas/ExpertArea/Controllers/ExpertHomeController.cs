using Core;
using Infra;
using Infra.Dto;
using Infra.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Web.Areas.ExpertArea.Controllers
{
    [Area("ExpertArea")]
    public class ExpertHomeController : Controller
    {
        IExpertRepo repo;
        IArticleRepo articleRepo;
        CompanyContext cntx;

        public ExpertHomeController(IExpertRepo repo,IArticleRepo articleRepo, CompanyContext cntx)
        {
            this.repo = repo;
            this.articleRepo = articleRepo;
            this.cntx = cntx;
        }
    public async Task<IActionResult> Index() //dashboard index
        {
            if(HttpContext.Session.GetString("ExpertID")==null)
            {
                return RedirectToAction("Login", "ManageExpert", new { area = "" });
            }

            var article = await articleRepo.GetAll();
            return View(article);


            //string expertId =
            //    HttpContext.Session.GetString("ExpertID");

            //// Not logged in
            //if (string.IsNullOrEmpty(expertId))
            //{
            //    return RedirectToAction(
            //        "Login",
            //        "ManageExpert",
            //        new { area = "" }
            //    );
            //}

            //Expert expert = await repo.GetById(
            //    Convert.ToInt64(expertId)
            //);

            //if (expert == null)
            //{
            //    HttpContext.Session.Clear();

            //    return RedirectToAction(
            //        "Login",
            //        "ManageExpert",
            //        new { area = "" }
            //    );
            //}

            //return View(expert);

            
        }



        public async Task<IActionResult> MyProfile()
        { 
            var expertId = HttpContext.Session.GetString("ExpertID");

            if (string.IsNullOrEmpty(expertId))
            {
                return RedirectToAction(
                    "Login",
                    "ManageExpert",
                    new { area = "" });
            }

            var expert = await repo.GetById(Convert.ToInt64(expertId));

            if (expert == null)
            {
                HttpContext.Session.Remove("ExpertID");

                return RedirectToAction(
                    "Login",
                    "ManageExpert",
                    new { area = "" });
            }

            return View(expert);
        }


        [HttpGet]
        public IActionResult ChangePassword()
        {
            string expertId =
                HttpContext.Session.GetString("ExpertID");

            if (string.IsNullOrEmpty(expertId))
            {
                return RedirectToAction(
                    "Login",
                    "ManageExpert",
                    new { area = "" }
                );
            }

            return View();
        }


        // =========================
        // CHANGE PASSWORD POST
        // =========================

        [HttpPost]
        public async Task<IActionResult> ChangePassword(
           ChangePasswordDto  model)
        {
            string expertId =
                HttpContext.Session.GetString("ExpertID");

            if (string.IsNullOrEmpty(expertId))
            {
                return RedirectToAction(
                    "Login",
                    "ManageExpert",
                    new { area = "" }
                );
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Int64 id = Convert.ToInt64(expertId);

            bool result = await repo.ChangePassword(
                id,
                model.OldPassword,
                model.NewPassword
            );

            if (!result)
            {
                ModelState.AddModelError(
                    "OldPassword",
                    "Old password is incorrect."
                );

                return View(model);
            }

            TempData["SuccessMessage"] =
                "Password changed successfully.";

            return RedirectToAction("Index");
        }

     
        public async Task<IActionResult> Query()
        {
            var queries = await cntx.ExpertQuerys
                .Include(q => q.Users)
                .Include(q => q.QuerySolutions)
                .OrderByDescending(q => q.ExpertQueryID)
                .ToListAsync();

            return View(queries);
        }


        [HttpGet]
        public async Task<IActionResult> Solution(long id)
        {
            var query = await cntx.ExpertQuerys
                .Include(q => q.Users)
                .FirstOrDefaultAsync(q => q.ExpertQueryID == id);

            if (query == null)
            {
                return NotFound();
            }

            return View(query);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Solution(long ExpertQueryID, string QuerySolutionDesc)
        {
            string expertIdString = HttpContext.Session.GetString("ExpertID");

            if (!long.TryParse(expertIdString, out long expertId))
            {
                return RedirectToAction("Login", "ManageExpert");
            }
            var query = await cntx.ExpertQuerys
                    .FirstOrDefaultAsync(q => q.ExpertQueryID == ExpertQueryID);

            if (query == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(QuerySolutionDesc))
            {
                TempData["Message"] = "Please enter solution.";

                return RedirectToAction("Solution",
                    new { id = ExpertQueryID });
            }

            bool exists = await cntx.QuerySolutions
                .AnyAsync(s => s.ExpertQueryID == ExpertQueryID);

            if (exists)
            {
                TempData["Message"] = "Query already solved.";
                return RedirectToAction("SolvedQueries");
            }

            QuerySolution rec = new QuerySolution
            {
                ExpertQueryID = ExpertQueryID,
                ExpertID = expertId,
                QuerySolutionDesc = QuerySolutionDesc.Trim()
            };

            cntx.QuerySolutions.Add(rec);

            await cntx.SaveChangesAsync();

            TempData["Message"] = "Solution saved successfully.";

            return RedirectToAction("Query");
        }
    }
}